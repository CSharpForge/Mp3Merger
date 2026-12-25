# CSharpForge MP3 Merger

A lightweight Windows desktop app for merging multiple MP3 files into a single file.

<a href="https://apps.microsoft.com/detail/9NDKPQZKF05K">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="https://get.microsoft.com/images/en-us%20light.svg">
    <img src="https://get.microsoft.com/images/en-us%20dark.svg" alt="Get CSharpForge MP3 Merger from Microsoft" width="200">
  </picture>
</a>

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

Install it from the [Microsoft Store](https://apps.microsoft.com/detail/9NDKPQZKF05K), which also keeps it up to date.

Or grab the latest build from the [Releases](../../releases) page, unzip it, and run `Mp3Merger.exe`.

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

## Releases

Releases make themselves. Every push to `main` that changes the app (not just documents or
workflows) is built, gets the next version number (`1.0.0` becomes `1.0.1`) and is published on
the [Releases](../../releases) page by `.github/workflows/release.yml`. If something fails,
nothing is released. For a bigger step (`1.1.0` or `2.0.0`), run the Release workflow by hand from
the Actions tab and pick `minor` or `major`.

## Microsoft Store

`.github/workflows/store.yml` packages the app as an MSIX and sends it to the Microsoft Store
with Microsoft's [Store Developer CLI](https://learn.microsoft.com/windows/apps/publish/msstore-dev-cli/github-actions).
Every new release is packaged (`1.2.3` as `1.2.3.0`) and sent for certification.
You can also run it by hand from the Actions tab, which by default leaves the submission as a
draft in Partner Center. It does nothing until `STORE_IDENTITY_NAME` is set, and with the identity
variables set but no `STORE_PRODUCT_ID` it only builds the package and keeps it on the run's page.

The package isn't signed here: the Store signs MSIX packages itself.

### One-time setup

1. **Let GitHub reach Partner Center.** In Partner Center, under Account settings > User
   management > Microsoft Entra applications, add (or create) an Entra app and give it the
   **Manager** role. In the Entra admin center, create a client secret for that app.
2. **Add these secrets** (Settings > Secrets and variables > Actions > Secrets; organization
   secrets work too, so both apps can share them):
   - `AZURE_AD_TENANT_ID`: the Entra tenant ID
   - `AZURE_AD_APPLICATION_CLIENT_ID`: the app's Application (client) ID
   - `AZURE_AD_APPLICATION_SECRET`: the client secret
   - `SELLER_ID`: your Seller ID from Partner Center (Account settings > Legal info > Developer)
3. **Add these variables** (same page, Variables tab). The identity values are in Partner Center
   under your app > Product management > Product identity, and must match exactly:
   - `STORE_PRODUCT_ID`: the Store ID (12 characters, starts with `9`)
   - `STORE_IDENTITY_NAME`: Package/Identity/Name
   - `STORE_PUBLISHER`: Package/Identity/Publisher (starts with `CN=`)
   - `STORE_PUBLISHER_DISPLAY_NAME`: Package/Properties/PublisherDisplayName
   - `STORE_DISPLAY_NAME`: the app name you reserved in Partner Center
   - `STORE_ARCH` (optional): `x86,x64` by default, packed as an `.msixbundle`. Keep at least two:
     the live app is a bundle, and the Store then only accepts bundles
4. **Turn on GitHub Actions** for this repository if it's off.

Microsoft only lets an app be updated this way once it's live in the Store. For a brand-new app,
reserve the name in Partner Center, set the identity variables (everything except
`STORE_PRODUCT_ID`), run the workflow by hand, and upload the `.msix` from the run's page in your
first Partner Center submission. After that one is live, add `STORE_PRODUCT_ID`.

### Releasing

- The version must be higher than the one live in the Store, and the Store only accepts a last
  part of `0` (the workflow makes `v1.2.3` into `1.2.3.0`).
- The Store's automated publishing works for free apps only.
- Store listing text and screenshots stay as they are in Partner Center; only the package changes.

## Project structure

- `Mp3Merger/MainForm.cs` — main window: file list, drag and drop, output path, merge progress
- `Mp3Merger/Audio/Mp3Layout.cs` — finds where a file's audio frames start and end, past its tags
- `Mp3Merger/Audio/Mp3Concatenator.cs` — joins the files on a background thread, with progress and cancel
- `Mp3Merger/Audio/XingHeader.cs` — builds the header that tells players the merged file's length
- `Mp3Merger/Controls/FileListView.cs` — flicker-free list with a drop position line
- `Mp3Merger/Models/TrackItem.cs` — one file in the list
- `Mp3Merger/Program.cs` — application entry point

## Privacy

The app works entirely on your PC and sends nothing over the internet. See the [privacy policy](PRIVACY.md).
