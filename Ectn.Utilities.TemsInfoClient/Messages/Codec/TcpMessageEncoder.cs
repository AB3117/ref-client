using System;
using System.IO;
using System.Text;

namespace Ectn.Utilities.TemsInfo {

    internal partial class TcpMessageEncoder : IMessageEncoder, IDisposable {

        private const byte HEADER_START_MARKER = 0x02;
        private const int HEADER_BYTE_SIZE = 8;
        private const int HEADER_LENGTH_OFFSET = 4;

        private MemoryStream stream;
        private BinaryWriter writer;

        public byte SequenceNo { get; private set; }

        public TcpMessageEncoder(byte sequenceNo, TemsInfoMessageType messageType) {
            this.SequenceNo = sequenceNo;

            stream = new MemoryStream();
            writer = new BinaryWriter(stream, Encoding.UTF8, true);

            writer.Write(HEADER_START_MARKER);
            writer.Write(sequenceNo);
            writer.Write((ushort)messageType);
            writer.Write((uint)0); // Set content length temporarily to 0 
        }

        public void Dispose() {
            if (writer != null) {
                writer.Dispose();
                writer = null;
            }

            if (stream != null) {
                stream.Dispose();
                stream = null;
            }
        }

        public byte[] GetBytes() {
            writer.Flush();

            // Update the content length field with the correct length
            stream.Position = HEADER_LENGTH_OFFSET;
            writer.Write((uint)(stream.Length - HEADER_BYTE_SIZE));

            return stream.ToArray();
        }

        public void Write(bool value) {
            writer.Write(value ? (byte)1 : (byte)0);
        }

        public void Write(byte value) {
            writer.Write(value);
        }

        public void Write(sbyte value) {
            writer.Write(value);
        }

        public void Write(short value) {
            writer.Write(value);
        }

        public void Write(ushort value) {
            writer.Write(value);
        }

        public void Write(int value) {
            writer.Write(value);
        }

        public void Write(uint value) {
            writer.Write(value);
        }

        public void Write(long value) {
            writer.Write(value);
        }

        public void Write(ulong value) {
            writer.Write(value);
        }

        public void Write(float value) {
            writer.Write(value);
        }

        public void Write(double value) {
            writer.Write(value);
        }

        public void Write(DateTime value) {
            writer.Write(value.Ticks);
        }

        public void Write(string value, int size) {
            byte[] stringBytes = Encoding.UTF8.GetBytes(value);
            int bytesWritten = Math.Min(size, stringBytes.Length);
            writer.Write(stringBytes, 0, bytesWritten);
            for (int i = bytesWritten; i < size; i++) {
                writer.Write((byte)0);
            }
        }

        public void Write(byte[] bytes) {
            if (bytes != null) {
                writer.Write(bytes.Length);
                writer.Write(bytes);
            } else {
                writer.Write(0);
            }
        }
    }
}
