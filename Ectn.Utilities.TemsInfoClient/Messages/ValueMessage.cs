using System;
using System.Text;

namespace Ectn.Utilities.TemsInfo {

    public partial class ValueMessage : AbstractMessage {

        private const int STRING_SIZE_NAME = 100;

        #region Props

        public override TemsInfoMessageType MessageType {
            get {
                return TemsInfoMessageType.Value;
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
        /// Name of the value.
        /// </summary>
        public string Name {
            get;
            private set;
        }

        /// <summary>
        /// Data type of the value.
        /// </summary>
        public TemsInfoDataType Type {
            get;
            private set;
        }

        public object OldValue {
            get;
            private set;
        }

        public object NewValue {
            get;
            private set;
        }

        #endregion Props

        public ValueMessage(IMessageDecoder decoder) : base(decoder) {
        }

        #region Overridden

        protected override void Decode(IMessageDecoder reader) {
            Timestamp = reader.ReadDateTime();
            RoadNo = reader.ReadInt32();
            DeviceNo = reader.ReadInt32();
            Name = reader.ReadString(STRING_SIZE_NAME);
            Type = (TemsInfoDataType)reader.ReadUInt16();
            OldValue = ReadValue(Type, reader.ReadBytes());
            NewValue = ReadValue(Type, reader.ReadBytes());
        }

        #endregion Overridden

        #region Utils

        private object ReadValue(TemsInfoDataType type, byte[] valueBytes) {
            switch (type) {
                case TemsInfoDataType.Bool_1:
                    byte? result = valueBytes.Length > 0 ? valueBytes[0] : (byte?)null;
                    return result.HasValue ? (bool?)(result.Value != 0) : null;
                case TemsInfoDataType.UInt_8:
                    return valueBytes.Length > 0 ? valueBytes[0] : (byte?)null;
                case TemsInfoDataType.Int_16:
                    return valueBytes.Length > 0 ? BitConverter.ToInt16(valueBytes, 0) : (short?)null;
                case TemsInfoDataType.UInt_16:
                    return valueBytes.Length > 0 ? BitConverter.ToUInt16(valueBytes, 0) : (ushort?)null;
                case TemsInfoDataType.Int_32:
                    return valueBytes.Length > 0 ? BitConverter.ToInt32(valueBytes, 0) : (int?)null;
                case TemsInfoDataType.UInt_32:
                    return valueBytes.Length > 0 ? BitConverter.ToUInt32(valueBytes, 0) : (uint?)null;
                case TemsInfoDataType.Int_64:
                    return valueBytes.Length > 0 ? BitConverter.ToInt64(valueBytes, 0) : (long?)null;
                case TemsInfoDataType.DateTime:
                    return valueBytes.Length > 0 ? new DateTime(BitConverter.ToInt64(valueBytes, 0)) : (DateTime?)null;
                case TemsInfoDataType.Float_32:
                    return valueBytes.Length > 0 ? BitConverter.ToSingle(valueBytes, 0) : (float?)null;
                case TemsInfoDataType.Float_64:
                    return valueBytes.Length > 0 ? BitConverter.ToDouble(valueBytes, 0) : (double?)null;
                case TemsInfoDataType.String:
                case TemsInfoDataType.Unknown:
                default:
                    if (valueBytes.Length > 0) {
                        return Encoding.UTF8.GetString(valueBytes);
                    } else {
                        return null;
                    }
            }
        }

        #endregion Utils
    }
}