using System;

namespace Ectn.Utilities.TemsInfo {

    public partial class DataMessage : AbstractMessage {

        private const int STRING_SIZE_NAME = 100;
        private const int STRING_SIZE_TYPE = 200;

        #region Props

        public override TemsInfoMessageType MessageType {
            get {
                return TemsInfoMessageType.Data;
            }
        }

        /// <summary>
        /// Time when the message was sent.
        /// </summary>
        public DateTime Timestamp {
            get;
            private set;
        }

        /// <summary>
        /// Zero-based number of the road according to the "Information"
        /// message.
        /// </summary>
        public int RoadNo {
            get;
            private set;
        }

        /// <summary>
        /// Number of the device that triggered this event.
        /// </summary>
        public int DeviceNo {
            get;
            private set;
        }

        /// <summary>
        /// Name of the data source.
        /// </summary>
        public string Name {
            get;
            private set;
        }

        /// <summary>
        /// Name of the data type used for the data payload.
        /// </summary>
        public string Type {
            get;
            private set;
        }

        /// <summary>
        /// The data as a sequence of bytes.
        /// </summary>
        public byte[] Data {
            get;
            private set;
        }

        #endregion Props

        /// <summary>
        /// Creates a <c>DataMessage</c> from received bytes.
        /// </summary>
        public DataMessage(IMessageDecoder decoder) : base(decoder) { 
        }

        #region Overridden

        protected override void Decode(IMessageDecoder reader) {
            Timestamp = reader.ReadDateTime();
            RoadNo = reader.ReadInt32();
            DeviceNo = reader.ReadInt32();
            Name = reader.ReadString(STRING_SIZE_NAME);
            Type = reader.ReadString(STRING_SIZE_TYPE);
            Data = reader.ReadBytes();
        }

        #endregion Overridden
    }
}
