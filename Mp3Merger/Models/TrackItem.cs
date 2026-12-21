using Mp3Merger.Audio;
using System.IO;

namespace Mp3Merger.Models
{
    /// <summary>One file in the list to merge.</summary>
    internal sealed class TrackItem
    {
        public TrackItem(string fullPath, long size, Mp3Layout layout)
        {
            FullPath = fullPath;
            Size = size;
            Layout = layout;
        }

        public string FullPath { get; private set; }

        public string FileName { get { return Path.GetFileName(FullPath); } }

        public string Folder { get { return Path.GetDirectoryName(FullPath); } }

        public long Size { get; private set; }

        /// <summary>Null when the file couldn't be read when it was added.</summary>
        public Mp3Layout Layout { get; private set; }

        public string FormatText { get { return Layout == null ? "Couldn't read" : Layout.FormatText; } }

        public bool LooksLikeMp3 { get { return Layout != null && Layout.IsMp3; } }

        public static TrackItem Load(string path)
        {
            var info = new FileInfo(path);
            Mp3Layout layout = null;
            try
            {
                layout = Mp3Layout.Read(path);
            }
            catch (IOException)
            {
            }
            catch (System.UnauthorizedAccessException)
            {
            }

            return new TrackItem(info.FullName, info.Length, layout);
        }
    }
}
