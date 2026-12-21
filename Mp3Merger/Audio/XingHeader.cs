using System;
using System.Collections.Generic;

namespace Mp3Merger.Audio
{
    /// <summary>
    /// Builds a Xing header frame: a silent first frame that tells players how
    /// many frames and bytes the file holds, so they show the right length and
    /// can seek in it even when the merged files use different bitrates.
    /// </summary>
    internal static class XingHeader
    {
        private const int FramesFlag = 0x1;
        private const int BytesFlag = 0x2;
        private const int TocFlag = 0x4;

        /// <param name="formatHeader">A frame header from the audio, for its MPEG version, sample rate and channels.</param>
        /// <param name="frameOffsets">Start of every audio frame, counted from the first audio byte after this header.</param>
        /// <param name="audioBytes">Total bytes of audio after this header.</param>
        /// <returns>The frame bytes, or null if no frame size fits.</returns>
        public static byte[] Build(uint formatHeader, IList<long> frameOffsets, long audioBytes)
        {
            if (frameOffsets == null || frameOffsets.Count == 0 || audioBytes <= 0) return null;

            // Same version, layer, sample rate, channel mode and flags; no CRC, no padding.
            uint baseHeader = (formatHeader & 0xFFFE0DCFu) | 0x00010000u;
            baseHeader &= ~(3u << 4); // mode extension
            int sideInfo = Mp3Layout.SideInfoLength(baseHeader);
            int needed = 4 + sideInfo + 4 + 4 + 4 + 4 + 100;

            uint header = 0;
            int frameLength = 0;
            for (uint bitrateIndex = 1; bitrateIndex <= 14; bitrateIndex++)
            {
                uint candidate = (baseHeader & ~(0xFu << 12)) | (bitrateIndex << 12);
                int length = Mp3Layout.FrameLength(candidate);
                if (length >= needed)
                {
                    header = candidate;
                    frameLength = length;
                    break;
                }
            }

            if (frameLength == 0) return null;

            var frame = new byte[frameLength];
            WriteUInt32(frame, 0, header);

            int offset = 4 + sideInfo;
            frame[offset++] = (byte)'X';
            frame[offset++] = (byte)'i';
            frame[offset++] = (byte)'n';
            frame[offset++] = (byte)'g';
            WriteUInt32(frame, offset, FramesFlag | BytesFlag | TocFlag);
            offset += 4;
            WriteUInt32(frame, offset, (uint)frameOffsets.Count);
            offset += 4;

            long totalBytes = frameLength + audioBytes;
            WriteUInt32(frame, offset, (uint)Math.Min(uint.MaxValue, totalBytes));
            offset += 4;

            // Table of contents: for each percent of the playing time, where in
            // the file it starts, as a fraction of 256.
            for (int i = 0; i < 100; i++)
            {
                int frameIndex = (int)((long)i * frameOffsets.Count / 100);
                long position = frameLength + frameOffsets[frameIndex];
                frame[offset + i] = (byte)Math.Min(255, position * 256 / totalBytes);
            }

            return frame;
        }

        private static void WriteUInt32(byte[] buffer, int offset, uint value)
        {
            buffer[offset] = (byte)(value >> 24);
            buffer[offset + 1] = (byte)(value >> 16);
            buffer[offset + 2] = (byte)(value >> 8);
            buffer[offset + 3] = (byte)value;
        }
    }
}
