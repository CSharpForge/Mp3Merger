using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;

namespace Mp3Merger.Audio
{
    /// <summary>
    /// Where the audio frames of one MP3 file start and end, once the tags
    /// around them are left out, plus the basic format of its first frame.
    /// </summary>
    internal sealed class Mp3Layout
    {
        // How far past the ID3v2 tag to look for the first audio frame.
        private const int FrameSearchLimit = 256 * 1024;

        private static readonly int[] BitratesMpeg1Layer3 =
            { 0, 32, 40, 48, 56, 64, 80, 96, 112, 128, 160, 192, 224, 256, 320, 0 };

        private static readonly int[] BitratesMpeg2Layer3 =
            { 0, 8, 16, 24, 32, 40, 48, 56, 64, 80, 96, 112, 128, 144, 160, 0 };

        private static readonly int[,] SampleRates =
        {
            { 11025, 12000, 8000 },  // MPEG 2.5
            { 0, 0, 0 },             // reserved
            { 22050, 24000, 16000 }, // MPEG 2
            { 44100, 48000, 32000 }, // MPEG 1
        };

        /// <summary>First byte to copy (after ID3v2 tags and any Xing/Info/VBRI header frame).</summary>
        public long AudioStart { get; private set; }

        /// <summary>Byte after the last one to copy (before ID3v1 and APEv2 tags).</summary>
        public long AudioEnd { get; private set; }

        public long AudioLength { get { return Math.Max(0, AudioEnd - AudioStart); } }

        /// <summary>True when an MPEG Layer III frame was found.</summary>
        public bool IsMp3 { get; private set; }

        public int SampleRate { get; private set; }

        /// <summary>The 4-byte header of the first frame found, or 0.</summary>
        public uint FirstFrameHeader { get; private set; }

        public bool IsMono { get; private set; }

        /// <summary>Short description such as "44.1 kHz, stereo", or "Unknown format".</summary>
        public string FormatText
        {
            get
            {
                if (!IsMp3) return "Unknown format";
                double khz = SampleRate / 1000.0;
                return khz.ToString(khz % 1 == 0 ? "0" : "0.0###", System.Globalization.CultureInfo.CurrentCulture)
                    + " kHz, " + (IsMono ? "mono" : "stereo");
            }
        }

        public static Mp3Layout Read(string path)
        {
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                return Read(stream);
            }
        }

        public static Mp3Layout Read(Stream stream)
        {
            var layout = new Mp3Layout();
            long length = stream.Length;

            long start = SkipId3v2Tags(stream, length);
            long end = FindAudioEnd(stream, length);
            if (end <= start)
            {
                // Tags overlap or the file is tiny: keep everything rather than guess.
                start = 0;
                end = length;
            }

            layout.AudioStart = start;
            layout.AudioEnd = end;

            long searchLength = Math.Min(end - start, FrameSearchLimit + 4096);
            if (searchLength >= 4)
            {
                var buffer = ReadAt(stream, start, (int)searchLength);
                int offset = FindFirstFrame(buffer, Math.Min(buffer.Length, FrameSearchLimit));
                if (offset >= 0)
                {
                    uint header = ReadHeader(buffer, offset);
                    layout.IsMp3 = true;
                    layout.FirstFrameHeader = header;
                    layout.SampleRate = SampleRates[(header >> 19) & 3, (header >> 10) & 3];
                    layout.IsMono = ((header >> 6) & 3) == 3;

                    // Anything before the first frame is junk or padding; leave it out.
                    long frameStart = start + offset;
                    long audioStart = frameStart;

                    // A Xing/Info/VBRI frame describes only this file's length, so a
                    // player that trusts it would show the wrong length for the merged
                    // file. It holds no audio, so it is safe to drop.
                    if (IsVbrHeaderFrame(buffer, offset, header))
                    {
                        int frameLength = FrameLength(header);
                        if (frameLength > 0 && frameStart + frameLength <= end)
                        {
                            audioStart = frameStart + frameLength;
                        }
                    }

                    layout.AudioStart = audioStart;
                }
            }

            return layout;
        }

        private static long SkipId3v2Tags(Stream stream, long length)
        {
            long position = 0;
            while (position + 10 <= length)
            {
                var header = ReadAt(stream, position, 10);
                if (header.Length < 10 || header[0] != 'I' || header[1] != 'D' || header[2] != '3')
                {
                    break;
                }

                // The size is "syncsafe": 7 bits per byte.
                if ((header[6] | header[7] | header[8] | header[9]) >= 0x80)
                {
                    break;
                }

                long size = (header[6] << 21) | (header[7] << 14) | (header[8] << 7) | header[9];
                bool hasFooter = (header[5] & 0x10) != 0;
                long tagLength = 10 + size + (hasFooter ? 10 : 0);
                if (position + tagLength > length)
                {
                    break;
                }

                position += tagLength;
            }

            return position;
        }

        private static long FindAudioEnd(Stream stream, long length)
        {
            long end = length;

            // ID3v1: the last 128 bytes, starting with "TAG".
            if (end >= 128)
            {
                var tag = ReadAt(stream, end - 128, 3);
                if (tag.Length == 3 && tag[0] == 'T' && tag[1] == 'A' && tag[2] == 'G')
                {
                    end -= 128;
                }
            }

            // APEv2: a 32-byte footer starting with "APETAGEX" just before ID3v1.
            if (end >= 32)
            {
                var footer = ReadAt(stream, end - 32, 32);
                if (footer.Length == 32 && Encoding.ASCII.GetString(footer, 0, 8) == "APETAGEX")
                {
                    long size = BitConverter.ToUInt32(footer, 12);
                    uint flags = BitConverter.ToUInt32(footer, 20);
                    bool hasHeader = (flags & 0x80000000u) != 0;
                    long tagLength = size + (hasHeader ? 32 : 0);
                    if (tagLength >= 32 && tagLength <= end)
                    {
                        end -= tagLength;
                    }
                }
            }

            return end;
        }

        private static int FindFirstFrame(byte[] buffer, int searchEnd)
        {
            for (int i = 0; i + 4 <= searchEnd; i++)
            {
                if (buffer[i] != 0xFF || (buffer[i + 1] & 0xE0) != 0xE0)
                {
                    continue;
                }

                uint header = ReadHeader(buffer, i);
                int frameLength = FrameLength(header);
                if (frameLength <= 0)
                {
                    continue;
                }

                // Confirm with the next frame when it is in the buffer, so a stray
                // 0xFF byte in junk data is not taken for the start of the audio.
                int next = i + frameLength;
                if (next + 4 <= buffer.Length)
                {
                    uint nextHeader = ReadHeader(buffer, next);
                    if (FrameLength(nextHeader) <= 0 || !SameStream(header, nextHeader))
                    {
                        continue;
                    }
                }

                return i;
            }

            return -1;
        }

        private static bool SameStream(uint a, uint b)
        {
            // Same MPEG version, layer and sample rate.
            const uint mask = (3u << 19) | (3u << 17) | (3u << 10);
            return (a & mask) == (b & mask);
        }

        /// <summary>
        /// Positions of every audio frame between <see cref="AudioStart"/> and
        /// <see cref="AudioEnd"/>. Junk between frames is skipped over.
        /// </summary>
        /// <param name="onBytesScanned">Called now and then with the bytes scanned so far.</param>
        public List<long> ScanFrames(Stream stream, Action<long> onBytesScanned, CancellationToken cancellationToken)
        {
            var frames = new List<long>();
            if (!IsMp3) return frames;

            const int chunkSize = 256 * 1024;
            byte[] buffer = new byte[0];
            long bufferStart = AudioStart;
            long position = AudioStart;
            int sinceReport = 0;

            while (position + 4 <= AudioEnd)
            {
                if (position + 4 > bufferStart + buffer.Length)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    bufferStart = position;
                    buffer = ReadAt(stream, position, (int)Math.Min(chunkSize, AudioEnd - position));
                    if (buffer.Length < 4) break;
                    if (onBytesScanned != null && ++sinceReport >= 4)
                    {
                        sinceReport = 0;
                        onBytesScanned(position - AudioStart);
                    }
                }

                int offset = (int)(position - bufferStart);
                int frameLength = FrameLength(ReadHeader(buffer, offset));
                if (frameLength > 0 && position + frameLength <= AudioEnd)
                {
                    frames.Add(position);
                    position += frameLength;
                }
                else if (frameLength > 0)
                {
                    // A cut-off last frame: copied as it is, but not counted.
                    break;
                }
                else
                {
                    position++;
                }
            }

            if (onBytesScanned != null) onBytesScanned(AudioLength);
            return frames;
        }

        /// <summary>Length in bytes of an MPEG Layer III frame, or 0 if the header is not one.</summary>
        internal static int FrameLength(uint header)
        {
            if ((header & 0xFFE00000u) != 0xFFE00000u) return 0;

            int version = (int)((header >> 19) & 3);
            int layer = (int)((header >> 17) & 3);
            int bitrateIndex = (int)((header >> 12) & 0xF);
            int sampleRateIndex = (int)((header >> 10) & 3);
            int padding = (int)((header >> 9) & 1);

            if (version == 1 || layer != 1 || bitrateIndex == 0 || bitrateIndex == 15 || sampleRateIndex == 3)
            {
                return 0;
            }

            bool mpeg1 = version == 3;
            int bitrate = (mpeg1 ? BitratesMpeg1Layer3 : BitratesMpeg2Layer3)[bitrateIndex] * 1000;
            int sampleRate = SampleRates[version, sampleRateIndex];
            int samplesPerSlot = mpeg1 ? 144 : 72;
            return samplesPerSlot * bitrate / sampleRate + padding;
        }

        /// <summary>Bytes of side information after the header (and CRC) of a Layer III frame.</summary>
        internal static int SideInfoLength(uint header)
        {
            bool mpeg1 = ((header >> 19) & 3) == 3;
            bool mono = ((header >> 6) & 3) == 3;
            return mpeg1 ? (mono ? 17 : 32) : (mono ? 9 : 17);
        }

        private static bool IsVbrHeaderFrame(byte[] buffer, int offset, uint header)
        {
            bool hasCrc = ((header >> 16) & 1) == 0;
            int xing = offset + 4 + (hasCrc ? 2 : 0) + SideInfoLength(header);
            if (Matches(buffer, xing, "Xing") || Matches(buffer, xing, "Info"))
            {
                return true;
            }

            return Matches(buffer, offset + 36, "VBRI");
        }

        private static bool Matches(byte[] buffer, int offset, string text)
        {
            if (offset < 0 || offset + text.Length > buffer.Length) return false;
            for (int i = 0; i < text.Length; i++)
            {
                if (buffer[offset + i] != text[i]) return false;
            }
            return true;
        }

        private static uint ReadHeader(byte[] buffer, int offset)
        {
            return ((uint)buffer[offset] << 24) | ((uint)buffer[offset + 1] << 16)
                | ((uint)buffer[offset + 2] << 8) | buffer[offset + 3];
        }

        private static byte[] ReadAt(Stream stream, long position, int count)
        {
            var buffer = new byte[count];
            stream.Position = position;
            int read = 0;
            while (read < count)
            {
                int n = stream.Read(buffer, read, count - read);
                if (n == 0) break;
                read += n;
            }

            if (read < count)
            {
                Array.Resize(ref buffer, read);
            }

            return buffer;
        }
    }
}
