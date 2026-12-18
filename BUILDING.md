# Building and inspecting the installer

## Build the Windows installer

On Windows x64 with the .NET Framework 4.8 compiler, clone or extract this repository to a writable folder. Review the scripts and run the following from PowerShell in that folder.

```powershell
.\Build.ps1
```

The script packages the Python sources and textual patches in `payload`, then invokes the framework C# compiler. The result is `Reborn-Community-Repairs-v4.exe`. No game is needed to build the installer. Build timestamps can change the executable hash. The published SHA-256 applies to the release asset.

## What happens when you run it

1. **App.cs** resolves a chosen Reborn folder, presents controls and asks before making changes.
2. **Core.cs** starts the existing Reborn Python interpreter in an isolated working directory. Run it as a normal user in a trusted installation. The installer requests elevation only for the final write into protected folders.
3. **payload/__main__.py** checks the EU input hash and selects a matching source profile. It normalizes CRLF to LF, verifies SHA-256 before and after applying each temporary edit and uses the existing Ninja build commands to select compilation flags. Original source and object files are left in place.
4. **payload/gf_xbox.py** draws buttons using Pillow and a locally installed font. It encodes changes against the player's local controller atlas. Both controller layouts are checked together. No font, controller atlas or retail graphics are bundled.
5. The audio generator reads the player's two Reborn mixer inputs and EU ELF file. The installer checks the normalized mixer output against **payload/mixer.sha**. The game program is linked locally.
6. The installer verifies staged files and uses adjacent backups during replacement. Run it again before an upstream update to restore the originals.

## Review the changes

- **payload/patch.json** targets b232dcb. **payload/main.json** targets 6d4ccca. Each key is a relative source path. Its value contains the input digest, output digest and line replacements. Each edit uses a zero-based start, exclusive end and replacement string. Apply edits in reverse order.
- **payload/source.diff** documents the original development patch. The newer source profile uses the existing upstream high-LS mixer dispatcher and retains later changes. The [upstream contribution branch](https://github.com/Crypt0Boi/GodfatherReborn/tree/community-repairs-v4) shows the new source integration, including the native setup changes.
- The standalone installer works after Reborn Setup. The contribution branch also changes Reborn's own generator invocation and lock file so it can build from source. These are different delivery methods. Use one at a time.

Do not commit local build outputs, game assets or generated game code. Check [the upstream contribution rules](https://github.com/whompay/GodfatherReborn/blob/main/CONTRIBUTING.md) before sharing a report.
