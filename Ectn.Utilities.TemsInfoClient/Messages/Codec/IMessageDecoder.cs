using System;

namespace Ectn.Utilities.TemsInfo {

    public interface IMessageDecoder {
        byte SequenceNo { get; }
        bool ReadBoolean();
        byte ReadByte();
        sbyte ReadSByte();
        short ReadInt16();
        ushort ReadUInt16();
        int ReadInt32();
        uint ReadUInt32();
        long ReadInt64();
        ulong ReadUInt64();
        float ReadSingle();
        double ReadDouble();
        DateTime ReadDateTime();
        string ReadString(int size);
        byte[] ReadBytes();
        byte[] ReadBytes(int size);
        byte[] GetContentBytes();
    }
}
