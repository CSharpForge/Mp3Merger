using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace Mp3Merger.Audio
{
    internal sealed class MergeProgress
    {
        public MergeProgress(int fileNumber, int fileCount, string fileName, int percent, bool writing)
        {
            Writing = writing;
            FileNumber = fileNumber;
            FileCount = fileCount;
            FileName = fileName;
            Percent = percent;
        }

        /// <summary>1-based number of the file being copied.</summary>
        public int FileNumber { get; private set; }

        public int FileCount { get; private set; }

        public string FileName { get; private set; }

        /// <summary>0 to 100 for the whole merge.</summary>
        public int Percent { get; private set; }

        /// <summary>False while the files are being read, true while the merged file is written.</summary>
        public bool Writing { get; private set; }
    }

    /// <summary>
    /// Joins MP3 files into one by copying their audio frames in order, leaving
    /// out each file's tags so they don't end up in the middle of the result.
    /// </summary>
    internal static class Mp3Concatenator
    {
        private const int BufferSize = 128 * 1024;

        /// <summary>
        /// Writes the merged file. The result goes to a temporary file next to
        /// <paramref name="outputPath"/> first and only replaces it once every
        /// file was copied, so a cancelled or failed merge leaves nothing behind.
        /// </summary>
        /// <returns>The size of the merged file in bytes.</returns>
        public static long Merge(IList<string> inputPaths, string outputPath,
            IProgress<MergeProgress> progress, CancellationToken cancellationToken)
        {
            if (inputPaths == null) throw new ArgumentNullException("inputPaths");
            if (string.IsNullOrEmpty(outputPath)) throw new ArgumentNullException("outputPath");

            int count = inputPaths.Count;
            var layouts = new Mp3Layout[count];
            long totalBytes = 0;
            for (int i = 0; i < count; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                layouts[i] = Mp3Layout.Read(inputPaths[i]);
                totalBytes += layouts[i].AudioLength;
            }

            // The progress bar gives the first quarter to reading the files
            // and the rest to writing the merged file.
            var tracker = new ProgressTracker(progress, count, totalBytes);

            // Pass 1: find every frame, so the merged file can start with a
            // header that gives its true length.
            var frameOffsets = new List<long>();
            bool allMp3 = true;
            long audioBytes = 0;
            for (int i = 0; i < count; i++)
            {
                string name = Path.GetFileName(inputPaths[i]);
                tracker.Scanning(i, name, 0);
                if (!layouts[i].IsMp3)
                {
                    allMp3 = false;
                }
                else if (allMp3)
                {
                    using (var input = OpenRead(inputPaths[i]))
                    {
                        int index = i;
                        long fileStart = layouts[i].AudioStart;
                        long fileOffset = audioBytes;
                        foreach (long frame in layouts[i].ScanFrames(input,
                            scanned => tracker.Scanning(index, name, scanned), cancellationToken))
                        {
                            frameOffsets.Add(fileOffset + frame - fileStart);
                        }
                    }
                }

                audioBytes += layouts[i].AudioLength;
                tracker.Scanned(layouts[i].AudioLength);
            }

            byte[] xingFrame = allMp3 && count > 0
                ? XingHeader.Build(layouts[0].FirstFrameHeader, frameOffsets, audioBytes)
                : null;

            // Pass 2: write. The result goes to a temporary file first.
            string tempPath = outputPath + ".part";
            bool done = false;
            try
            {
                var buffer = new byte[BufferSize];
                using (var output = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    if (xingFrame != null)
                    {
                        output.Write(xingFrame, 0, xingFrame.Length);
                    }

                    for (int i = 0; i < count; i++)
                    {
                        string name = Path.GetFileName(inputPaths[i]);
                        tracker.Writing(i, name, 0);

                        using (var input = OpenRead(inputPaths[i]))
                        {
                            input.Position = layouts[i].AudioStart;
                            long remaining = layouts[i].AudioLength;
                            while (remaining > 0)
                            {
                                cancellationToken.ThrowIfCancellationRequested();
                                int read = input.Read(buffer, 0, (int)Math.Min(buffer.Length, remaining));
                                if (read == 0)
                                {
                                    throw new IOException("\"" + name + "\" changed while it was being merged.");
                                }

                                output.Write(buffer, 0, read);
                                remaining -= read;
                                tracker.Writing(i, name, read);
                            }
                        }
                    }

                    output.Flush(true);
                }

                cancellationToken.ThrowIfCancellationRequested();
                if (File.Exists(outputPath))
                {
                    File.Delete(outputPath);
                }

                File.Move(tempPath, outputPath);
                done = true;
                return new FileInfo(outputPath).Length;
            }
            finally
            {
                if (!done)
                {
                    TryDelete(tempPath);
                }
            }
        }

        private static FileStream OpenRead(string path)
        {
            return new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        }

        private sealed class ProgressTracker
        {
            private readonly IProgress<MergeProgress> progress;
            private readonly int fileCount;
            private readonly long totalBytes;
            private long scannedBefore;
            private long written;
            private int lastPercent = -1;
            private int lastFile = -1;

            public ProgressTracker(IProgress<MergeProgress> progress, int fileCount, long totalBytes)
            {
                this.progress = progress;
                this.fileCount = fileCount;
                this.totalBytes = Math.Max(1, totalBytes);
            }

            public void Scanning(int fileIndex, string name, long scannedInFile)
            {
                Report(fileIndex, name, (int)((scannedBefore + scannedInFile) * 25 / totalBytes), false);
            }

            public void Scanned(long fileBytes)
            {
                scannedBefore += fileBytes;
            }

            public void Writing(int fileIndex, string name, int bytes)
            {
                written += bytes;
                Report(fileIndex, name, 25 + (int)(written * 75 / totalBytes), true);
            }

            private void Report(int fileIndex, string name, int percent, bool writing)
            {
                if (progress == null) return;
                percent = Math.Max(0, Math.Min(100, percent));
                int fileKey = writing ? fileIndex + fileCount : fileIndex;
                if (percent == lastPercent && fileKey == lastFile) return;
                lastPercent = percent;
                lastFile = fileKey;
                progress.Report(new MergeProgress(fileIndex + 1, fileCount, name, percent, writing));
            }
        }

        private static void TryDelete(string path)
        {
            try
            {
                if (File.Exists(path)) File.Delete(path);
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }
}
