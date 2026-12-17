namespace WaveLibrary
{
    public class PCMFile : IDisposable
    {
        /// <summary>
        /// Loop Start Point
        /// </summary>
        public long LoopStart = -1;

        /// <summary>
        /// Loop End Point
        /// </summary>
        public long LoopEnd = -1;

        /// <summary>
        /// Number of Channels
        /// </summary>
        public int Channels;

        /// <summary>
        /// Sample Rate (in Hz)
        /// </summary>
        public int SampleRate;

        /// <summary>
        /// The Bit Depth of the Audio File
        /// </summary>
        public PCMFormat BitDepth;

        internal byte[] _Data;

        public void Dispose()
        {
            _Data = new byte[0];
        }

        /// <summary>
        /// Reads a PCM File
        /// </summary>
        /// <param name="Filename">File to read</param>
        public virtual void Read(string Filename)
        {

        }

        public virtual void Write(string Filename)
        {

        }

        public long Size()
        {
            return _Data.Length;
        }

        public long SampleCount()
        {
            if (BitDepth == PCMFormat.PCM8)
            {
                return _Data.Length / Channels;
            }
            else if (BitDepth == PCMFormat.PCM16)
            {
                return (_Data.Length / 2) / Channels;
            }
            else if (BitDepth == PCMFormat.PCM32)
            {
                return (_Data.Length / 4) / Channels;
            } else
            {
                throw new InvalidCastException("Unable to get byte formatted PCM data - Data is " + BitDepth);
            }
        }

        /// <summary>
        /// Returns Wave Data
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidCastException">Thrown if data is not PCM8, PCM16, or PCM32</exception>
        public dynamic Data()
        {
            if (BitDepth == PCMFormat.PCM8)
            {
                return _Data;
            }
            else if (BitDepth == PCMFormat.PCM16)
            {
                ushort[] data = new ushort[_Data.Length / 2];
                for (int i = 0; i < _Data.Length; i += 2)
                {
                    data[i / 2] = BitConverter.ToUInt16(new byte[] { _Data[i], _Data[i + 1] });
                }
                return data;
            }
            else if (BitDepth == PCMFormat.PCM32)
            {
                uint[] data = new uint[_Data.Length / 4];
                for (int i = 0; i < _Data.Length; i += 4)
                {
                    data[i / 2] = BitConverter.ToUInt32(new byte[] { _Data[i], _Data[i + 1], _Data[i + 2], _Data[i + 3] });
                }
                return data;
            }
            else
            {
                throw new InvalidCastException("Unable to get byte formatted PCM data - Data is " + BitDepth);
            }
        }
    }

    public enum PCMFormat : ushort
    {
        PCM8 = 8,
        PCM16 = 16,
        PCM32 = 32
    }
}
