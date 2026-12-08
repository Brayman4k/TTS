using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace TTS
{
    internal sealed class WaveData
    {
        internal byte[] Samples;
        internal int SampleRate;
        internal short Channels;
        internal static WaveData Parse(byte[] bytes)
        {
            if (bytes == null || bytes.Length < 44) throw new InvalidDataException(L.T("Áudio WAV incompleto."));
            using (var reader = new BinaryReader(new MemoryStream(bytes)))
            {
                if (Encoding.ASCII.GetString(reader.ReadBytes(4)) != "RIFF") throw new InvalidDataException();
                uint riffSize = reader.ReadUInt32();
                if (riffSize + 8L > bytes.Length || Encoding.ASCII.GetString(reader.ReadBytes(4)) != "WAVE") throw new InvalidDataException();
                var result = new WaveData(); bool format = false;
                while (reader.BaseStream.Position + 8 <= riffSize + 8L)
                {
                    string id = Encoding.ASCII.GetString(reader.ReadBytes(4));
                    uint length = reader.ReadUInt32(); long start = reader.BaseStream.Position;
                    if (start + length > riffSize + 8L || length > int.MaxValue) throw new InvalidDataException();
                    if (id == "fmt ")
                    {
                        if (length < 16 || reader.ReadUInt16() != 1) throw new InvalidDataException(L.T("Use WAV PCM de 16 bits."));
                        result.Channels = reader.ReadInt16(); result.SampleRate = reader.ReadInt32();
                        int byteRate = reader.ReadInt32(); short block = reader.ReadInt16(); short bits = reader.ReadInt16();
                        if ((result.Channels != 1 && result.Channels != 2) || bits != 16 || result.SampleRate < 8000 || result.SampleRate > 192000 || block != result.Channels * 2 || byteRate != result.SampleRate * block) throw new InvalidDataException();
                        format = true;
                    }
                    else if (id == "data") result.Samples = reader.ReadBytes((int)length);
                    reader.BaseStream.Position = start + length + (length % 2);
                }
                if (!format || result.Samples == null || result.Samples.Length == 0 || result.Samples.Length % (result.Channels * 2) != 0) throw new InvalidDataException();
                return result;
            }
        }
    }

    // A dedicated waveOut handle keeps volume changes confined to this application.
    internal sealed class WavePlayer : IDisposable
    {
        [StructLayout(LayoutKind.Sequential, Pack = 2)]
        private struct WaveFormat { public ushort Tag, Channels; public uint SamplesPerSec, AvgBytesPerSec; public ushort BlockAlign, BitsPerSample, ExtraSize; }
        [StructLayout(LayoutKind.Sequential)]
        private struct WaveHeader { public IntPtr Data; public uint Length, Recorded; public UIntPtr User; public uint Flags, Loops; public IntPtr Next; public UIntPtr Reserved; }
        [DllImport("winmm.dll")] private static extern uint waveOutOpen(out IntPtr handle, uint device, ref WaveFormat format, IntPtr callback, IntPtr instance, uint flags);
        [DllImport("winmm.dll")] private static extern uint waveOutPrepareHeader(IntPtr handle, IntPtr header, uint size);
        [DllImport("winmm.dll")] private static extern uint waveOutWrite(IntPtr handle, IntPtr header, uint size);
        [DllImport("winmm.dll")] private static extern uint waveOutUnprepareHeader(IntPtr handle, IntPtr header, uint size);
        [DllImport("winmm.dll")] private static extern uint waveOutReset(IntPtr handle);
        [DllImport("winmm.dll")] private static extern uint waveOutClose(IntPtr handle);
        [DllImport("winmm.dll")] private static extern uint waveOutPause(IntPtr handle);
        [DllImport("winmm.dll")] private static extern uint waveOutRestart(IntPtr handle);
        [DllImport("winmm.dll")] private static extern uint waveOutSetVolume(IntPtr handle, uint volume);
        private IntPtr handle, header;
        private GCHandle buffer;
        private bool prepared;
        internal bool Paused { get; private set; }
        internal bool IsPlaying { get { return header != IntPtr.Zero && (((WaveHeader)Marshal.PtrToStructure(header, typeof(WaveHeader))).Flags & 1) == 0; } }
        internal void Play(byte[] wav, int volume)
        {
            WaveData data = WaveData.Parse(wav); Stop();
            var format = new WaveFormat { Tag = 1, Channels = (ushort)data.Channels, SamplesPerSec = (uint)data.SampleRate, BitsPerSample = 16, BlockAlign = (ushort)(data.Channels * 2), AvgBytesPerSec = (uint)(data.SampleRate * data.Channels * 2) };
            Check(waveOutOpen(out handle, uint.MaxValue, ref format, IntPtr.Zero, IntPtr.Zero, 0));
            try {
                buffer = GCHandle.Alloc(data.Samples, GCHandleType.Pinned);
                header = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(WaveHeader)));
                Marshal.StructureToPtr(new WaveHeader { Data = buffer.AddrOfPinnedObject(), Length = (uint)data.Samples.Length }, header, false);
                Check(waveOutPrepareHeader(handle, header, HeaderSize)); prepared = true;
                SetVolume(volume); Check(waveOutWrite(handle, header, HeaderSize));
            } catch { Stop(); throw; }
        }
        private static uint HeaderSize { get { return (uint)Marshal.SizeOf(typeof(WaveHeader)); } }
        private static void Check(uint result) { if (result != 0) throw new InvalidOperationException(L.T("Não foi possível usar o dispositivo de áudio.")); }
        internal void SetVolume(int percent)
        {
            if (handle == IntPtr.Zero) return;
            uint gain = (uint)(Math.Max(0, Math.Min(100, percent)) * 65535 / 100);
            Check(waveOutSetVolume(handle, gain | (gain << 16)));
        }
        internal void TogglePause()
        {
            if (!IsPlaying) return;
            Check(Paused ? waveOutRestart(handle) : waveOutPause(handle)); Paused = !Paused;
        }
        internal void Stop()
        {
            if (handle != IntPtr.Zero) {
                waveOutReset(handle);
                if (prepared) waveOutUnprepareHeader(handle, header, HeaderSize);
                waveOutClose(handle); handle = IntPtr.Zero;
            }
            prepared = false;
            if (header != IntPtr.Zero) { Marshal.FreeHGlobal(header); header = IntPtr.Zero; }
            if (buffer.IsAllocated) buffer.Free(); Paused = false;
        }
        public void Dispose() { Stop(); }
    }
}
