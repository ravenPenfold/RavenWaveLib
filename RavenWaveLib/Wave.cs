using System.Diagnostics;
using System.Security.Cryptography;
using WaveLibrary;

namespace RavenWaveLib
{
    public class Wave : PCMFile
    {
        public override void Write(string Filename)
        {
            using (BinaryWriter w = new BinaryWriter(File.Open(Filename, FileMode.Create)))
            {
                w.Write(new char[4] { 'R', 'I', 'F', 'F' });
                w.Write((int)0);                                // Temporary
                w.Write(new char[4] { 'W', 'A', 'V', 'E' });

                // Begin with Format Chunk
                w.Write(new char[4] { 'f', 'm', 't', ' ' });
                w.Write((int)10);
                w.Write((short)1);
                w.Write((ushort)Channels);
                w.Write((uint)SampleRate);
                ushort BlockAlign = (ushort)(Channels * Math.Ceiling((double)(SampleRate / 8)));
                w.Write((uint)(SampleRate * BlockAlign));
                w.Write(BlockAlign);
                w.Write((ushort)BitDepth);

                // Write data
                w.Write(new char[4] { 'd', 'a', 't', 'a' });
                w.Write(_Data.Length);
                w.Write(_Data);

                // Check if we need to write SMPL chunk, if so write it
                if (LoopStart != -1 && LoopEnd != -1)
                {
                    w.Write(new char[4] { 's', 'm', 'p', 'l' });
                    w.Write((int)0);                                // size
                    int s = (int)w.BaseStream.Position;
                    w.Write((int)0);                                // manufacter
                    w.Write((int)0);                                // product
                    w.Write(1 / SampleRate);                        // sample period
                    w.Write((int)60);                               // midi note
                    w.Write((int)0);                                // midi pitch
                    w.Write((int)0);                                // smpte format
                    w.Write((int)0);                                // smpte offset
                    w.Write((int)1);                                // no loops
                    w.Write((int)0);                                // sampler data
                    w.Write((int)0);                                // id
                    w.Write((int)0);                                // type
                    w.Write((int)LoopStart);                        // Loop Start
                    w.Write((int)LoopEnd);                          // Loop End
                    w.Write((int)0);                                // fraction
                    w.Write((int)0);                                // play count
                    int s2 = (int)w.BaseStream.Position - s;
                    w.BaseStream.Seek(s-4, SeekOrigin.Begin);
                    w.Write(s2);
                    w.BaseStream.Seek(0, SeekOrigin.End);
                }

                int size = (int)w.BaseStream.Position;
                w.BaseStream.Seek(0, SeekOrigin.Begin);
                w.Write(new char[4] { 'R', 'I', 'F', 'F' });
                w.Write(size);
            }
        }
        public override void Read(string Filename)
        {
            using (BinaryReader r = new BinaryReader(File.OpenRead(Filename)))
            {
                Debug.WriteLine("Opening " + Filename);
                if (!FileUtils.DetermineIfValidID(r.ReadBytes(4), "RIFF"))
                {
                    throw new InvalidDataException("Not a valid RIFF file");
                }
                r.ReadBytes(4);         // we dont need to read this...
                if (!FileUtils.DetermineIfValidID(r.ReadBytes(4), "WAVE"))
                {
                    throw new InvalidDataException("Not a valid WAVE file");
                }
                // now we read
                while (r.BaseStream.Position < r.BaseStream.Length)
                {
                    int ChunkSize;
                    switch (FileUtils.TranslateIDToString(r.ReadBytes(4)))
                    {
                        case "fmt ":
                            ChunkSize = r.ReadInt32();
                            short FormatTag = r.ReadInt16();
                            if (FormatTag != 1)
                            {
                                throw new InvalidDataException("WAVE format is not PCM");
                            }
                            Channels = r.ReadUInt16();
                            SampleRate = r.ReadInt32();
                            uint BytesPerSec = r.ReadUInt32();
                            ushort BlockAlign = r.ReadUInt16();
                            ushort bits = r.ReadUInt16();
                            if (bits == 8)
                            {
                                BitDepth = PCMFormat.PCM8;
                            }
                            else if (bits == 16)
                            {
                                BitDepth = PCMFormat.PCM16;
                            }
                            else if (bits == 32)
                            {
                                BitDepth = PCMFormat.PCM32;
                            }
                            else
                            {
                                throw new InvalidDataException("Not a recognised or valid PCM format. Bit Depth was " + bits);
                            }
                            if (BytesPerSec != Math.Ceiling((double)((SampleRate * BlockAlign))) || BlockAlign != Math.Ceiling((double)(Channels * (bits / 8))))
                            {
                                throw new InvalidDataException("Data is corrupt!");
                            }
                            break;
                        case "data":
                            ChunkSize = r.ReadInt32();
                            _Data = r.ReadBytes(ChunkSize);
                            break;
                        case "smpl":
                            ChunkSize = r.ReadInt32();
                            for(int i = 0; i < 7; i++)
                            {
                                // skip over uneeded
                                r.ReadInt32();
                            }
                            int noLoops = r.ReadInt32();
                            int noExtraData = r.ReadInt32();
                            for(int l = 0; l < noLoops; l++)
                            {
                                r.ReadInt32();
                                int type = r.ReadInt32();           // Unused rn
                                LoopStart = r.ReadInt32();
                                LoopEnd = r.ReadInt32();
                                r.ReadInt32();
                                int loopCount = r.ReadInt32();      // Unused rn
                            }
                            break;
                        default:
                            ChunkSize = r.ReadInt32();
                            r.BaseStream.Seek(ChunkSize, SeekOrigin.Current);
                            break;
                    }
                }
            }
        }
    }
}
