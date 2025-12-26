using System;
using System.IO;
using System.Threading;
using System.Xml.Linq;

namespace Ectn.Utilities.TemsInfo {

    public abstract partial class AbstractMessage {

        private ManualResetEventSlim confirmationEvent;

        #region Props

        /// <summary>
        /// Type of this message
        /// </summary>
        public abstract TemsInfoMessageType MessageType { get; }

        /// <summary>
        /// Whether this a response to another message (true) or the request (false)
        /// </summary>
        public virtual bool IsResponse => false;

        /// <summary>
        /// Sequence number that was set in the header of this message
        /// </summary>
        public byte MessageSequenceNo { get; private set; }

        /// <summary>
        /// Time / date when this message structure was created.
        /// </summary>
        public DateTime CreationTimestamp { get; }

        /// <summary>
        /// Success or error code of the response 
        /// </summary>
        public TemsInfoErrorCode ResponseCode { get; set; }

        #endregion Props

        protected AbstractMessage() {
            CreationTimestamp = DateTime.Now;
        }

        protected AbstractMessage(IMessageDecoder decoder) {
            MessageSequenceNo = decoder.SequenceNo;
            Decode(decoder);
        }

        #region Internal Access

        internal bool WaitForCompletion(TimeSpan confirmationTimeout, CancellationToken cancellationToken) {
            return confirmationEvent?.Wait(confirmationTimeout, cancellationToken) ?? true;
        }

        internal void SetResponse(byte confirmedSequenceNo, TemsInfoErrorCode errorCode) {
            if (errorCode == TemsInfoErrorCode.Success) {
                if (confirmedSequenceNo == MessageSequenceNo) {
                    ResponseCode = errorCode;
                    confirmationEvent?.Set();
                } else {
                    throw new InvalidDataException($"Confirmation for sequence number {MessageSequenceNo} expected but received {confirmedSequenceNo}");
                }
            } else {
                ResponseCode = errorCode;
                confirmationEvent?.Set();
            }
        }

        #endregion Internal Access

        #region Protected Access

        protected abstract void Decode(IMessageDecoder decoder);

        public void EncodeMessage(IMessageEncoder encoder) {
            MessageSequenceNo = encoder.SequenceNo;
            if (!IsResponse) {
                confirmationEvent = new ManualResetEventSlim(false);
            }

            Encode(encoder);
        }

        protected virtual void Encode(IMessageEncoder encoder) {
        }

        protected XDocument ToXDocument(byte[] bytes) {
            if (bytes.Length > 0) {
                using (MemoryStream stream = new MemoryStream(bytes)) {
                    return XDocument.Load(stream);
                }
            } else {
                return null;
            }
        }

        #endregion Protected Access
    }
}