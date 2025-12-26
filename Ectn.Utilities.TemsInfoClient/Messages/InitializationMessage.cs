using System.IO;

namespace Ectn.Utilities.TemsInfo {

    public class InitializationMessage : AbstractMessage {

        public override TemsInfoMessageType MessageType => TemsInfoMessageType.Initialization;

        public TemsInfoVersion ClientVersion { get; private set; }

        public InitializationMessage(IMessageDecoder decoder) : base(decoder) {
        }

        public InitializationMessage(TemsInfoVersion clientVersion) {
            ClientVersion = clientVersion;
        }

        protected override void Decode(IMessageDecoder reader) {
            ClientVersion = (TemsInfoVersion)reader.ReadUInt32();
        }

        protected override void Encode(IMessageEncoder writer) {
            writer.Write((uint)ClientVersion);
        }
    }
}
