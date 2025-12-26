namespace Ectn.Utilities.TemsInfo {

    /// <summary>
    /// Specifies the type of errors that may occur while sending a message over the TEMS Info interface
    /// </summary>
    public enum TemsInfoErrorCode : int {

        /// <summary>
        /// The operation was successful.
        /// </summary>
        Success = 0,

        /// <summary>
        /// The server doesn't support the interface version of the client.
        /// </summary>
        ConnectionDeniedVersionMismatch = 1,

        /// <summary>
        /// The server has already the maximal number of clients connected.
        /// </summary>
        ConnectionDeniedTooManyClients = 2,

        /// <summary>
        /// The server already has an active connection for the specified client identifier.
        /// </summary>
        ConnectionDeniedAlreadyConnected = 4,

        /// <summary>
        /// The message was successfully received but has a message type that is unknown.
        /// </summary>
        ServerUnknownMessageType = 5,

        /// <summary>
        /// The operation was not possible because the credentials in the configuration are not valid or the privileges are insufficient.
        /// </summary>
        SetSiteAccessDenied = 3,

        /// <summary>
        /// The receiver was not in a state where the message could be processed.
        /// </summary>
        SetSiteInvalidState = 6,

        /// <summary>
        /// The configuration sent as payload of a SetSite message couldn't be successfully loaded on the TEMS Recorder
        /// </summary>
        SetSiteInvalidConfiguration = 7,

        /// <summary>
        /// The message was not confirmed in the specified time.
        /// </summary>
        ClientConfirmationTimedOut = 8,

        /// <summary>
        /// The client was not connected to a server, the message was not sent.
        /// </summary>
        ClientNotConnected = 9,

        /// <summary>
        /// While sending the message an unexpected error occurred.
        /// </summary>
        ClientErrorSending = 10,
    }
}