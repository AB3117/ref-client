using System;
using System.Text;
using System.Xml.Linq;

namespace Ectn.Utilities.TemsInfo {

    public partial class StatusMessage : AbstractMessage {

        #region Props

        public override TemsInfoMessageType MessageType => TemsInfoMessageType.Status;

        /// <summary>
        /// Time when the message was sent.
        /// </summary>
        public DateTime Timestamp { get; private set; }

        /// <summary>
        /// Global health state of the TEMS system.
        /// </summary>
        public TemsInfoHealthState SystemState { get; private set; }

        /// <summary>
        /// Detailed description of the system status.
        /// </summary>
        public byte[] Status { get; private set; }

        public XDocument StatusXml => ToXDocument(Status);

        #endregion Props

        public StatusMessage(IMessageDecoder decoder) : base(decoder) {
        }

        #region Overridden

        protected override void Decode(IMessageDecoder reader) {
            Timestamp = reader.ReadDateTime();
            SystemState = (TemsInfoHealthState)reader.ReadByte();
            Status = reader.ReadBytes();
        }

        public override string ToString() {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("TEMS Info Message of type \"{0}\":{1}", MessageType, Environment.NewLine);
            sb.AppendFormat("   Timestamp = {0:dd.MM.yyyy HH:mm:ss.fff}", Timestamp);
            sb.AppendLine();
            sb.AppendFormat("   System State = {0}", SystemState);
            sb.AppendLine();
            sb.AppendLine("Detailed Status:");
            sb.AppendLine(Status.ToString());
            sb.AppendLine();
            return sb.ToString();
        }

        #endregion Overridden
    }
}