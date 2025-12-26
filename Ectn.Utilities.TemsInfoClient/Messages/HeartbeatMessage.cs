using System;
using System.Text;

namespace Ectn.Utilities.TemsInfo {

    public partial class HeartbeatMessage : AbstractMessage {

        #region Props

        public override TemsInfoMessageType MessageType {
            get {
                return TemsInfoMessageType.Heartbeat;
            }
        }

        public uint SequenceNo {
            get;
            private set;
        }

        #endregion Props

        /// <summary>
        /// Creates a <c>HearbeatMessage</c> from received bytes.
        /// </summary>
        public HeartbeatMessage(IMessageDecoder decoder) : base(decoder) {
        }

        #region Overridden

        protected override void Decode(IMessageDecoder reader) {
            SequenceNo = reader.ReadUInt32();
        }

        public override string ToString() {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("TEMS Info Message of type \"{0}\":{1}", MessageType, Environment.NewLine);
            sb.AppendFormat("   Sequence Number = {0:#,##0}", SequenceNo);
            sb.AppendLine();
            return sb.ToString();
        }

        #endregion Overridden
    }
}
