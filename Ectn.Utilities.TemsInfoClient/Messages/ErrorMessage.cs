using System;
using System.Text;

namespace Ectn.Utilities.TemsInfo {

    public partial class ErrorMessage : AbstractMessage {

        private const int STRING_SIZE_MESSAGE = 300;

        #region Props

        public override TemsInfoMessageType MessageType => TemsInfoMessageType.Error;

        public override bool IsResponse => true;

        public TemsInfoErrorCode Code {
            get;
            private set;
        }

        public string Message {
            get;
            private set;
        }

        #endregion Props

        /// <summary>
        /// Creates a <c>ErrorMessage</c> from received bytes.
        /// </summary>
        public ErrorMessage(IMessageDecoder decoder) : base(decoder) {
        }

        #region Overridden

        protected override void Decode(IMessageDecoder reader) {
            Code = (TemsInfoErrorCode)reader.ReadInt32();
            Message = reader.ReadString(STRING_SIZE_MESSAGE);
        }

        public override string ToString() {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("TEMS Info Message of type \"{0}\":{1}", MessageType, Environment.NewLine);
            sb.AppendFormat("   Code = {0}", Code);
            sb.AppendLine();
            sb.AppendFormat("   Message = {0}", Message);
            sb.AppendLine();
            return sb.ToString();
        }

        #endregion Overridden
    }
}
