namespace Ectn.Utilities.TemsInfo {

    public class ConfirmationMessage : AbstractMessage {

        public override TemsInfoMessageType MessageType => TemsInfoMessageType.Confirmation;

        public override bool IsResponse => true;

        /// <summary>
        /// Sequence number from the header of the message that is confirmed by this message.
        /// </summary>
        public byte ConfirmSequenceNo { get; private set; }

        public ConfirmationMessage(IMessageDecoder decoder) : base(decoder) {
        }

        public ConfirmationMessage(byte confirmSequenceNo) {
            ConfirmSequenceNo = confirmSequenceNo;
        }

        protected override void Decode(IMessageDecoder decoder) {
            ConfirmSequenceNo = decoder.ReadByte();
        }

        protected override void Encode(IMessageEncoder encoder) {
            encoder.Write(ConfirmSequenceNo);
        }
    }
}
