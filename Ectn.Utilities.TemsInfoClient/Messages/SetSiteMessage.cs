using System.Xml.Linq;

namespace Ectn.Utilities.TemsInfo {

    public class SetSiteMessage : AbstractMessage {

        public override TemsInfoMessageType MessageType => TemsInfoMessageType.SetSite;

        public byte[] SiteConfiguration { get; private set; }

        public XDocument SiteConfigurationXml => ToXDocument(SiteConfiguration);

        public SetSiteMessage(IMessageDecoder decoder) : base(decoder) {
        }

        public SetSiteMessage(byte[] siteConfigurationBytes) {
            SiteConfiguration = siteConfigurationBytes;
        }

        protected override void Decode(IMessageDecoder reader) {
            SiteConfiguration = reader.ReadBytes();
        }

        protected override void Encode(IMessageEncoder writer) {
            writer.Write(SiteConfiguration);
        }
    }
}
