using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pdbtest
{
    public class PDB
    {
        class PDBHeader
        {
            // Magic
            public int BlockSize { get; }
            // FreeBlockMapBlock
            public int NumBlocks { get; }
            public int StreamDirectorySize { get; }
            public PDBHeader(int blockSize, int numBlocks, int streamDirectorySize)
            {
                BlockSize = blockSize;
                NumBlocks = numBlocks;
                StreamDirectorySize = streamDirectorySize;
            }
        }
        class Stream
        {
            PDB Parent { get; }
            List<int> BlockIdxs { get; }
            byte[] Data { get; }
            public BinaryReader Reader { get; }

            public Stream(PDB parent, params int[] blockIdxs) : this(parent, blockIdxs.ToList()) { }
            public Stream(PDB parent, List<int> blockIdxs)
            {
                Parent = parent;
                BlockIdxs = blockIdxs.ToList();
                List<byte> data = new List<byte>();
                foreach (int block in BlockIdxs)
                {
                    data.AddRange(parent.GetBlock(block));
                }
                Data = data.ToArray();
                Reader = new BinaryReader(new MemoryStream(Data));
            }
        }
        struct StreamDirectoryEntry
        {
            public int size;
            public List<int> blockIds;
        }

        byte[] Data { get; }
        BinaryReader Reader { get; }

        PDBHeader Header { get; set; }
        List<Stream> Streams { get; } = new List<Stream>();

        byte[] GetBlock(int id)
        {
            return Data[(id * (int)Header.BlockSize)..((id + 1) * (int)Header.BlockSize)];
        }
        void ReadPDBHeader()
        {
            int blockSize = Reader.ReadInt32At(0x20L);
            int numBlocks = Reader.ReadInt32At(0x28L);
            int streamDirSize = Reader.ReadInt32At(0x2CL);
            Header = new PDBHeader(blockSize, numBlocks, streamDirSize);
        }
        List<int> GetBlockIds(BinaryReader reader)
        {
            List<int> blockIds = new List<int>();
            int blockId = reader.ReadInt32();
            do
            {
                blockIds.Add(blockId);
                blockId = reader.ReadInt32();
            } while (blockId != 0 && !reader.IsEOF());
            return blockIds;
        }
        Stream GetStreamDirectory()
        {
            Reader.BaseStream.Seek(0x34, SeekOrigin.Begin);
            List<int> blockIds = GetBlockIds(Reader);

            Stream streamDirectoryMap = new Stream(this, blockIds);
            blockIds.Clear();

            blockIds = GetBlockIds(streamDirectoryMap.Reader);
            return new Stream(this, blockIds);
        }
        void InitStreamDirectory()
        {
            Stream streamDirectory = GetStreamDirectory();
            int numStreams = streamDirectory.Reader.ReadInt32();
            StreamDirectoryEntry[] streamInfos = new StreamDirectoryEntry[numStreams];
            for (int i = 0; i < numStreams; i++)
            {
                streamInfos[i] = new StreamDirectoryEntry();
                streamInfos[i].size = streamDirectory.Reader.ReadInt32();
            }
            for (int i = 0; i < numStreams; i++)
            {
                streamInfos[i].blockIds = new List<int>();
                for (int j = 0; j < Math.Ceiling(streamInfos[i].size / (float)Header.BlockSize); j++)
                {
                    streamInfos[i].blockIds.Add(streamDirectory.Reader.ReadInt32());
                }
            }
        }
        public PDB(byte[] data)
        {
            Data = data;
            Reader = new BinaryReader(new MemoryStream(Data));
            ReadPDBHeader();
            InitStreamDirectory();
        }
    }
}
