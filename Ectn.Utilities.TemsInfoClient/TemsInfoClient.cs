using System;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Linq;

[assembly: InternalsVisibleTo("Ectn.Utilities.TemsInfo_Test")]

namespace Ectn.Utilities.TemsInfo {

    public delegate void LogMessageHandler(string text, params object[] args);

    public class TemsInfoClient : IDisposable {

        #region Constant Values

        private const TemsInfoVersion CLIENT_VERSION = TemsInfoVersion.Current;

        private const int THREAD_ABORT_TIMEOUT = 5000;

        private const int HEADER_LENGTH = 8;

        #endregion Constant Values

        #region Fields

        private CancellationTokenSource stopTokenSource = new CancellationTokenSource();
        private Thread thrdReceiver;
        private Socket socket;
        private AbstractMessage pendingMessage;

        private byte sequenceNo;
        private readonly object sequenceNoLock = new object();

        private readonly object stateLock = new object();

        #endregion Fields

        #region Props

        public string Name {
            get;
            private set;
        }

        public string ClientIdentifier {
            get;
            private set;
        }

        public ClientConfiguration Configuration {
            get;
            private set;
        }

        public ConnectionState State {
            get;
            private set;
        }

        public int ReceiveTcpPacketSize {
            get;
            set;
        } = 8096;

        public bool DevelopmentDebugging {
            get;
            set;
        }

        #endregion Props

        #region Events

        public event LogMessageHandler OnLogMessage;

        public event Action<ConnectionState> OnConnectionStateChanged;

        public event Action<AbstractMessage> OnMessageReceived;

        #endregion Events

        public TemsInfoClient(string name) {
            Name = name;
            State = ConnectionState.New;
            sequenceNo = byte.MaxValue;

            Configuration = new ClientConfiguration();
        }

        #region Public Access

        /// <summary>
        /// Initializes the network connection and starts the initializing
        /// the communication.
        /// </summary>
        /// <param name="host">IP or name of the machine the server application is running on.</param>
        /// <param name="port">Port the server application is configured to listen for incoming connections.</param>
        /// <param name="clientIdentifier">Identification used to communicate to the server.</param>
        public void Initialize(string host, int port, string clientIdentifier) {
            this.ClientIdentifier = clientIdentifier;
            StartCommunication(host, port);
        }

        internal void SocketAbruptAbort() {
            socket.LingerState = new LingerOption(true, 0);
            socket.Close();
        }

        public void Dispose() {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Stops the communication and disposes the connection and any related
        /// resources.
        /// </summary>
        protected virtual void Dispose(bool disposing) {
            var localThread = thrdReceiver;
            thrdReceiver = null;

            if (localThread != null) {
                stopTokenSource.Cancel();
                if (!localThread.Join(THREAD_ABORT_TIMEOUT)) {
                    LogDebug("Receiver thread didn't terminate gracefully. Abort it now.");
                    try {
                        localThread.Abort();
                    } catch (PlatformNotSupportedException) {
                        // Abort is only supported on the Windows platform
                    }
                }

                stopTokenSource?.Dispose();
                stopTokenSource = null;
                ChangeState(ConnectionState.New);
            }
        }

        /// <summary>
        /// Changes the interface configuration.
        /// 
        /// If the connection to the server is already established the
        /// configuration is sent to the server immediatly.
        /// </summary>
        /// <param name="configuration">New interface configuration.</param>
        public TemsInfoErrorCode ChangeConfiguration(ClientConfiguration configuration) {
            Configuration = configuration;
            LogDebug("Configuration changed");
            if (State == ConnectionState.Ok) {
                return SendMessage(new ConfigurationMessage(ClientIdentifier, Configuration.ToBytes()));
            } else {
                return TemsInfoErrorCode.ClientNotConnected;
            }
        }

        /// <summary>
        /// Send a new site configuration to be set on the server.
        /// </summary>
        public TemsInfoErrorCode SetSite(XDocument siteConfiguration) {
            if (State == ConnectionState.Ok) {
                return SendMessage(new SetSiteMessage(ByteArrayHelper.GetBytes(siteConfiguration)));
            } else {
                return TemsInfoErrorCode.ClientNotConnected;
            }
        }

        #endregion Public Access

        #region Utils

        #region Communication Handling

        private void StartCommunication(string host, int port) {
            LogDebug("Creating socket connection to {0}:{1} ...", host, port);
            socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.IP);
            socket.Connect(host, port);
            LogDebug("... socket connected");

            thrdReceiver = new Thread(ReceiverRoutine) { Name = "TemsInfoReceiver", IsBackground = true };
            thrdReceiver.Start();

            // Start communication by sending the Initialization and then Configuration message
            var responseCode = SendMessage(new InitializationMessage(CLIENT_VERSION));
            if (responseCode == TemsInfoErrorCode.Success) {
                responseCode = SendMessage(new ConfigurationMessage(ClientIdentifier, Configuration.ToBytes()));
                if (responseCode != TemsInfoErrorCode.Success) {
                    ChangeState(ConnectionState.Error, $"Configuration message failed with code '{responseCode}'");
                }
            } else {
                ChangeState(ConnectionState.Error, $"Initialization message failed with code '{responseCode}'");
            }
        }

        private void ReceiverRoutine() {

            LogDebug("Receiver thread started");

            byte? serverSequenceNo = null;

            ChangeState(ConnectionState.Initializing);
            byte[] bufferHeader = new byte[HEADER_LENGTH];
            try {
                while (!stopTokenSource.IsCancellationRequested && socket.Connected) {

                    // Receive header
                    if (!Receive(bufferHeader, 0, bufferHeader.Length)) {
                        break;
                    }
                    byte headerSequenceNo = bufferHeader[1];
                    TemsInfoMessageType headerMessageType = (TemsInfoMessageType)BitConverter.ToUInt16(bufferHeader, 2);
                    uint headerMessageLength = BitConverter.ToUInt32(bufferHeader, 4);

                    // Check sequence number
                    if (serverSequenceNo.HasValue) {
                        byte expectedSequenceNo = (byte)(serverSequenceNo.Value == byte.MaxValue ? 0 : serverSequenceNo.Value + 1);
                        if (headerSequenceNo != expectedSequenceNo) {
                            Log("Seems we lost some messages: Expected sequence number = {0}, Received = {1}", expectedSequenceNo, headerSequenceNo);
                        }
                    }
                    serverSequenceNo = headerSequenceNo;

                    // Receive content
                    byte[] bufferContent = new byte[headerMessageLength];
                    if (!Receive(bufferContent, 0, bufferContent.Length)) {
                        break;
                    }

                    LogDebug($"Received message ({headerMessageType}, Seq: {headerSequenceNo}) from {ClientIdentifier}");

                    HandleReceivedMessage(headerMessageType, headerSequenceNo, bufferContent);
                }
            } catch (ThreadAbortException) {
                // Ignore
            } catch (Exception e) {
                Log("Error in receiver routine: {0}", e);
                ChangeState(ConnectionState.Error);
            } finally {
                socket.Close();
                socket.Dispose();
                socket = null;
                LogDebug("Receiver thread stopped");
            }
        }

        private bool Receive(byte[] buffer, int offset, int length) {
            while (length > 0) {
                var toBeRead = Math.Min(ReceiveTcpPacketSize, length);
                int bytesRead = socket.Receive(buffer, offset, toBeRead, SocketFlags.None);
                if (bytesRead == 0 || stopTokenSource.IsCancellationRequested) {
                    return false;
                }

                length -= bytesRead;
                offset += bytesRead;
            }

            return true;
        }

        #endregion Receiver Handling

        #region Message Handling

        private void HandleReceivedMessage(TemsInfoMessageType type, byte sequenceNo, byte[] bufferContent) {
            DateTime now = DateTime.Now;
            AbstractMessage message;
            using (var decoder = new TcpMessageDecorder(sequenceNo, bufferContent)) {
                switch (type) {
                    case TemsInfoMessageType.Confirmation:
                        var confirmationMessage = new ConfirmationMessage(decoder);
                        lock (stateLock) {
                            if (State == ConnectionState.Initializing) {
                                if (pendingMessage is ConfigurationMessage configurationMessage) {
                                    configurationMessage.SetResponse(configurationMessage.MessageSequenceNo, TemsInfoErrorCode.Success);
                                    ChangeState(ConnectionState.Ok);
                                } else {
                                    ChangeState(ConnectionState.Error);
                                }
                            } else {
                                pendingMessage?.SetResponse(confirmationMessage.ConfirmSequenceNo, TemsInfoErrorCode.Success);
                            }
                        }
                        message = confirmationMessage;
                        break;
                    case TemsInfoMessageType.Error:
                        var errorMessage = new ErrorMessage(decoder);
                        pendingMessage?.SetResponse(0, errorMessage.Code);

                        string errorText = string.IsNullOrEmpty(errorMessage.Message) ? $"Received error \"{errorMessage.Code}\"" : $"Received error \"{errorMessage.Code}\": {errorMessage.Message}";
                        switch (errorMessage.Code) {
                            case TemsInfoErrorCode.ConnectionDeniedVersionMismatch:
                            case TemsInfoErrorCode.ConnectionDeniedTooManyClients:
                            case TemsInfoErrorCode.ConnectionDeniedAlreadyConnected:
                            case TemsInfoErrorCode.ServerUnknownMessageType:
                            case TemsInfoErrorCode.ClientConfirmationTimedOut:
                            case TemsInfoErrorCode.ClientNotConnected:
                            case TemsInfoErrorCode.ClientErrorSending:
                                ChangeState(ConnectionState.Error, errorText);
                                break;
                            default:
                                Log(errorText);
                                break;
                        }

                        message = errorMessage;
                        break;
                    case TemsInfoMessageType.Information:
                        message = new InformationMessage(decoder);
                        if (pendingMessage is InitializationMessage initializationMessage) {
                            initializationMessage.SetResponse(0, TemsInfoErrorCode.Success);

                            // Do not send a confirmation because in this case the Information message is the confirmation for the Initialization message
                            OnMessageReceived?.Invoke(message);
                            message = null;
                        }
                        break;
                    case TemsInfoMessageType.Heartbeat:
                        message = new HeartbeatMessage(decoder);
                        break;
                    case TemsInfoMessageType.Vehicle:
                        message = new VehicleMessage(decoder);
                        break;
                    case TemsInfoMessageType.ObjectStart:
                        message = new ObjectStartMessage(decoder);
                        break;
                    case TemsInfoMessageType.ObjectStop:
                        message = new ObjectStopMessage(decoder);
                        break;
                    case TemsInfoMessageType.ObjectLocation:
                        message = new ObjectLocationMessage(decoder);
                        break;
                    case TemsInfoMessageType.Status:
                        message = new StatusMessage(decoder);
                        break;
                    case TemsInfoMessageType.Data:
                        message = new DataMessage(decoder);
                        break;
                    case TemsInfoMessageType.Value:
                        message = new ValueMessage(decoder);
                        break;
                    default:
                        Log("Received unexpected message of type \"{0}\" => Ignoring!", type);
                        message = null;
                        break;
                }
            }

            if (message != null) {
                if (!message.IsResponse) {
                    LogDebug($"Sending confirmation after {(DateTime.Now - now).TotalMilliseconds} ms");
                    SendMessage(new ConfirmationMessage(message.MessageSequenceNo));
                }

                OnMessageReceived?.Invoke(message);
                LogDebug($"OnMessageReceived done after {(DateTime.Now - now).TotalMilliseconds} ms");
            }
        }

        /// <summary>
        /// Sends given message handling the sequence number.
        /// </summary>
        /// <param name="message">Message payload.</param>
        /// <returns><c>True</c> if the message was sent successfully, otherwise <c>False</c>.</returns>
        private TemsInfoErrorCode SendMessage(AbstractMessage message) {
            TemsInfoErrorCode result;

            lock (this) {
                sequenceNo++;

                if (State != ConnectionState.Error) {
                    try {
                        Socket localSocket = this.socket;

                        if (localSocket == null) {
                            ChangeState(ConnectionState.Error, "Failed sending message: Socket is NULL!");
                            result = TemsInfoErrorCode.ClientNotConnected;
                        } else if (localSocket.Connected) {
                            LogDebug($"Sending message ({message.MessageType}, Seq: {sequenceNo}) ...");

                            byte[] bytesToSend;
                            var sentAlready = 0;

                            using (TcpMessageEncoder encoder = new TcpMessageEncoder(sequenceNo, message.MessageType)) {
                                message.EncodeMessage(encoder);
                                this.pendingMessage = message;
                                bytesToSend = encoder.GetBytes();
                                while (sentAlready != bytesToSend.Length) {
                                    var nrOfBytes = localSocket.Send(
                                        bytesToSend,
                                        sentAlready,
                                        Math.Min(8192, bytesToSend.Length - sentAlready),
                                        SocketFlags.None
                                    );
                                    if (nrOfBytes == 0 || stopTokenSource.IsCancellationRequested) {
                                        var a = 1;
                                        break;
                                    }

                                    sentAlready += nrOfBytes;
                                }
                            }

                            if (bytesToSend.Length != sentAlready) {
                                result = TemsInfoErrorCode.ClientErrorSending;
                                ChangeState(ConnectionState.Error, $"... message stopped sending at position {sentAlready} from total {bytesToSend.Length}");
                            } else {
                                // Do fire-and-forget if timeout is infinite
                                if (Configuration.ConfirmationTimeout <= 0) {
                                    message.SetResponse(message.MessageSequenceNo, TemsInfoErrorCode.Success);
                                    LogDebug("... message sent and auto-confirmed due to ConfirmationTimeout <= 0");
                                } else {
                                    LogDebug("... message sent");
                                }

                                if (!message.IsResponse) {
                                    if (message.WaitForCompletion(TimeSpan.FromSeconds(Configuration.ConfirmationTimeout), stopTokenSource.Token)) {
                                        result = message.ResponseCode;
                                        Log($"... message ({message.MessageType}, Seq: {sequenceNo}) confirmed");
                                    } else {
                                        result = TemsInfoErrorCode.ClientConfirmationTimedOut;
                                        Log($"... message ({message.MessageType}, Seq: {sequenceNo}) confirmation timed out ({Configuration.ConfirmationTimeout} s)");
                                    }
                                } else {
                                    result = TemsInfoErrorCode.Success;
                                }
                            }
                        } else {
                            ChangeState(ConnectionState.Error, "Failed sending message: Socket is not connected!");
                            result = TemsInfoErrorCode.ClientNotConnected;
                        }
                    } catch (OperationCanceledException) {
                        result = TemsInfoErrorCode.ClientNotConnected;
                    } catch (Exception e) {
                        ChangeState(ConnectionState.Error, $"Failed sending message: {e}");
                        result = TemsInfoErrorCode.ClientErrorSending;
                    } finally {
                        this.pendingMessage = null;
                    }
                } else {
                    result = TemsInfoErrorCode.ClientNotConnected;
                }

                if (result != TemsInfoErrorCode.Success) {
                    sequenceNo--;
                }
            }

            return result;
        }

        #endregion Message Handling

        #region State Handling

        protected void ChangeState(ConnectionState state) {
            ChangeState(state, null);
        }

        protected void ChangeState(ConnectionState state, string message, params object[] args) {
            lock (stateLock) {
                if (state != State) {
                    if (!string.IsNullOrEmpty(message)) {
                        Log("Changed connection state from \"{0}\" to \"{1}\": {2}", State, state, string.Format(message, args));
                    } else {
                        Log("Changed connection state from \"{0}\" to \"{1}\"", State, state);
                    }

                    State = state;
                    OnConnectionStateChanged?.Invoke(State);
                }
            }
        }

        public enum ConnectionState {
            New,
            Initializing,
            Ok,
            Error,
        }

        #endregion State Handling

        #region Log

        protected void Log(string message, params object[] args) {
            OnLogMessage?.Invoke(message, args);
        }

        protected void LogDebug(string message, params object[] args) {
            if (DevelopmentDebugging) {
                Log(message, args);
            }
        }

        #endregion Log

        #endregion Utils
    }
}
