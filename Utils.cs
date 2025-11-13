using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pdbtest
{
    internal static class Utils
    {
        public static int ReadInt32At(this BinaryReader reader, long offset)
        {
            long prevPos = reader.BaseStream.Position;
            reader.BaseStream.Position = offset;
            int val = reader.ReadInt32();
            reader.BaseStream.Position = prevPos;
            return val;
        }
        public static uint ReadUInt32At(this BinaryReader reader, long offset)
        {
            long prevPos = reader.BaseStream.Position;
            reader.BaseStream.Position = offset;
            uint val = reader.ReadUInt32();
            reader.BaseStream.Position = prevPos;
            return val;
        }
        public static bool IsEOF(this BinaryReader reader)
        {
            return reader.BaseStream.Position >= reader.BaseStream.Length;
        }
    }
}
