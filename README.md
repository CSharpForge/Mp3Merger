# Mp3Merger

A lightweight Windows desktop app for merging multiple MP3 files into a single file.

## Features

- Add files with **Add files**, or drag MP3 files or whole folders in from Explorer (files are sorted by name, with "Track 2" before "Track 10")
- Reorder by dragging rows, with **Move up** / **Move down**, or with Ctrl+Up / Ctrl+Down; select several files at once
- See each file's format and size, and a warning when files don't look like MP3s or don't share the same sample rate and channels
- Choose the merged file's folder and name with **Browse**; you're asked before an existing file is replaced
- The window stays responsive while merging, shows which file it's on, and can be cancelled (Cancel or Esc); a cancelled or failed merge leaves no partial file
- The merged file has no leftover tags from the source files in the middle, and starts with a header that gives its real length, so players show the right duration and can seek
- **Show in folder** when it's done
- Resizable window that stays sharp on high-DPI screens

## Requirements

- Windows
- [.NET Framework 4.7.2](https://dotnet.microsoft.com/download/dotnet-framework/net472) runtime (usually already installed on modern Windows)

## Download

Grab the latest build from the [Releases](../../releases) page, unzip it, and run `Mp3Merger.exe`.

## Usage

1. Launch `Mp3Merger.exe`.
2. Drag your `.mp3` files (or a folder of them) into the list, or click **Add files**.
3. Put them in the order you want them played, top to bottom: drag rows, or use **Move up** / **Move down**.
4. Under **Save as**, check the suggested path (`Merged.mp3` next to the first file) or click **Browse** to pick another.
5. Click **Merge**. When it's done, click **Show in folder** to find the file.

### Keyboard shortcuts

| Keys | Action |
| --- | --- |
| Ctrl+O | Add files |
| Delete | Remove the selected files |
| Ctrl+Up / Ctrl+Down | Move the selected files up or down |
| Ctrl+A | Select all files |
| Esc | Cancel a running merge |
| Alt + underlined letter | Jump to that button or field |

## How merging works

MP3 files are made of independent audio frames, so they can be joined without re-encoding. Mp3Merger copies the audio frames of each file in order and leaves out each file's tags (ID3v1, ID3v2, APEv2) and its Xing/Info/VBRI header frame. It then writes one new Xing header at the start with the frame count, byte count and seek table of the whole merged file. The audio itself is not changed, so there is no quality loss.

Files with different sample rates or channel counts can still be joined, but some players handle a change of format in the middle of a file badly, so the app warns about it. The merged file has no title or artist tags.

## Building from source

Open `Mp3Merger.sln` in Visual Studio (2019 or later, with the .NET desktop development workload) and build the `Mp3Merger` project, or build from the command line with MSBuild:

```
msbuild Mp3Merger.sln /p:Configuration=Release
```

The built executable will be in `Mp3Merger/bin/Release`.

## Project structure

- `Mp3Merger/MainForm.cs` — main window: file list, drag and drop, output path, merge progress
- `Mp3Merger/Audio/Mp3Layout.cs` — finds where a file's audio frames start and end, past its tags
- `Mp3Merger/Audio/Mp3Concatenator.cs` — joins the files on a background thread, with progress and cancel
- `Mp3Merger/Audio/XingHeader.cs` — builds the header that tells players the merged file's length
- `Mp3Merger/Controls/FileListView.cs` — flicker-free list with a drop position line
- `Mp3Merger/Models/TrackItem.cs` — one file in the list
- `Mp3Merger/Program.cs` — application entry point
