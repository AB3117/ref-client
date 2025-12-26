using System;
using System.IO;
using System.Text;

namespace Ectn.Utilities.TemsInfo {

    internal class TcpMessageDecorder : IMessageDecoder, IDisposable {

        private byte[] contentBytes;
        private BinaryReader reader;

        public byte SequenceNo { get; private set; }

        public TcpMessageDecorder(byte sequenceNo, byte[] contentBytes) {
            this.SequenceNo = sequenceNo;
            this.contentBytes = contentBytes;
            this.reader = new BinaryReader(new MemoryStream(contentBytes), Encoding.UTF8, false);
        }

        public void Dispose() {
            if (reader != null) {
                reader.Dispose();
                reader = null;
            }
        }

        public bool ReadBoolean() {
            return reader.ReadByte() != 0;
        }

        public byte ReadByte() {
            return reader.ReadByte();
        }

        public sbyte ReadSByte() {
            return reader.ReadSByte();
        }

        public short ReadInt16() {
            return reader.ReadInt16();
        }

        public ushort ReadUInt16() {
            return reader.ReadUInt16();
        }

        public int ReadInt32() {
            return reader.ReadInt32();
        }

        public uint ReadUInt32() {
            return reader.ReadUInt32();
        }

        public long ReadInt64() {
            return reader.ReadInt64();
        }

        public ulong ReadUInt64() {
            return reader.ReadUInt64();
        }

        public float ReadSingle() {
            return reader.ReadSingle();
        }

        public double ReadDouble() {
            return reader.ReadDouble();
        }

        public DateTime ReadDateTime() {
            return new DateTime(reader.ReadInt64());
        }

        public string ReadString(int size) {
            return Encoding.UTF8.GetString(reader.ReadBytes(size)).TrimEnd('\0');
        }

        public byte[] ReadBytes() {
            int byteSize = reader.ReadInt32();
            return reader.ReadBytes(byteSize);
        }

        public byte[] ReadBytes(int size) {
            return reader.ReadBytes(size);
        }

        public byte[] GetContentBytes() {
            return contentBytes;
        }
    }
}
