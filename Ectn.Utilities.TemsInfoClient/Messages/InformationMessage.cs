using System;
using System.Text;
using System.Xml.Linq;

namespace Ectn.Utilities.TemsInfo {

    public partial class InformationMessage : AbstractMessage {

        #region Props

        public override TemsInfoMessageType MessageType => TemsInfoMessageType.Information;

        public TemsInfoVersion ServerVersion { get; private set; }

        public byte[] RecorderConfiguration { get; private set; }

        public XDocument RecorderConfigurationXml => ToXDocument(RecorderConfiguration);

        public byte[] SiteConfiguration { get; private set; }

        public XDocument SiteConfigurationXml => ToXDocument(SiteConfiguration);
        
        #endregion Props

        /// <summary>
        /// Creates a <c>InformationMessage</c> from received bytes.
        /// </summary>
        public InformationMessage(IMessageDecoder decoder) : base(decoder) {
        }

        #region Overridden

        protected override void Decode(IMessageDecoder reader) {
            ServerVersion = (TemsInfoVersion)reader.ReadUInt32();
            RecorderConfiguration = reader.ReadBytes();
            SiteConfiguration = reader.ReadBytes();
        }

        public override string ToString() {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("TEMS Info Message of type \"{0}\":{1}", MessageType, Environment.NewLine);
            sb.AppendFormat("   Server Version = {0}.{1}",
                (uint)ServerVersion >> 16,
                (uint)ServerVersion & 0xFFFF);
            sb.AppendLine();
            sb.AppendLine("Recorder Configuration:");
            sb.AppendLine(RecorderConfiguration.ToString());
            sb.AppendLine();
            sb.AppendLine("Site Configuration:");
            if (SiteConfiguration != null) {
                sb.AppendLine(SiteConfiguration.ToString());
            }
            sb.AppendLine();
            return sb.ToString();
        }

        #endregion Overridden
    }
}
