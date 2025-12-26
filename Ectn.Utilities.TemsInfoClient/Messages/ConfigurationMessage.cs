namespace Ectn.Utilities.TemsInfo {

    /// <summary>
    /// Configuration message sent by the client. Contains the client identifier and the connection settings (user credentials, periods and message filters for the connection).
    /// </summary>
    public class ConfigurationMessage : AbstractMessage {

        private const int STRING_SIZE_CLIENT_IDENTIFIER = 100;

        public override TemsInfoMessageType MessageType => TemsInfoMessageType.Configuration;

        public string ClientIdentifier { get; private set; }

        public byte[] ClientConfigurationBytes { get; private set; }

        public ConfigurationMessage(IMessageDecoder decoder) : base(decoder) {
        }

        public ConfigurationMessage(string clientIdentifier, byte[] clientConfigurationBytes) {
            ClientIdentifier = clientIdentifier;
            ClientConfigurationBytes = clientConfigurationBytes;
        }

        protected override void Decode(IMessageDecoder reader) {
            ClientIdentifier = reader.ReadString(STRING_SIZE_CLIENT_IDENTIFIER);
            ClientConfigurationBytes = reader.ReadBytes();
        }

        protected override void Encode(IMessageEncoder writer) {
            writer.Write(ClientIdentifier, STRING_SIZE_CLIENT_IDENTIFIER);
            writer.Write(ClientConfigurationBytes);
        }
    }
}
