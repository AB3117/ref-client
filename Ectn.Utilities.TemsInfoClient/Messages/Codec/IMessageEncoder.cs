using System;

namespace Ectn.Utilities.TemsInfo {

    public partial interface IMessageEncoder {
        byte SequenceNo { get; }
        void Write(bool value);
        void Write(byte value);
        void Write(sbyte value);
        void Write(short value);
        void Write(ushort value);
        void Write(int value);
        void Write(uint value);
        void Write(long value);
        void Write(ulong value);
        void Write(float value);
        void Write(double value);
        void Write(DateTime value);
        void Write(string value, int size);
        void Write(byte[] bytes);
    }
}
