# Godfather Reborn Community Repairs

**Unofficial 4.0 public beta** for [Godfather Reborn by Whompay](https://github.com/whompay/GodfatherReborn). Windows x64 • European PS3 Don’s Edition • BLES00043 v1.01

This patch rebuilds selected parts of an existing Reborn installation. It includes changes to audio in heavy combat, Xbox input and prompts, character footing, sun shadows, depth offsets and single-player police behavior. It includes no retail game, compiled game executable, disc dump, save or original prompt atlas. The installer draws Xbox prompts locally.

## Install

1. Finish the original Reborn setup using your own EU copy. Make sure the standard game starts. Close it.
2. Open [Releases](https://github.com/Crypt0Boi/Godfather-Reborn-Community-Repairs/releases/tag/v4.0.0-beta.1) and select the **4.0 beta**. Download **Reborn-Community-Repairs-v4.exe**. The installer is unsigned. Verify the SHA-256 hash against the release checksums or build it yourself.
3. Run the installer as a normal Windows user. Select the folder with `Play The Godfather.cmd`, or select `godfather-recomp` or `build-install`.
4. Click **Install repairs**. Keep the window open while it compiles. Protected folders may require Windows administrator approval for the replacement step.
5. After verification, launch with the usual shortcut. The compatibility executable stays unchanged.

**Back up other mods first.** Rebuilding replaces other edits to the standard executable. The installer uses Reborn's Python, Ninja, LLVM, Visual Studio tools, compiled objects and local game inputs. Only use it with a trusted installation. A portable copy without its original build cache will not work.

## Compatibility

| Reborn reference | What was checked |
| --- | --- |
| [b232dcb](https://github.com/whompay/GodfatherReborn/commit/b232dcb87412ef1238f48973604007f32173ac8a) | Original development base. Local gameplay checks used this generation of Reborn. |
| [6d4ccca](https://github.com/whompay/GodfatherReborn/commit/6d4ccca5e6f9bd51d565027002161af0e464a1eb) | Newer source profile. Preserves upstream changes to input recording, graphics, the launcher and mixer dispatch. See [validation](TESTING.md). |

The installer checks the source files it needs, the EU executable input, prompt atlas and generated mixer. A matching profile is required. Local font or image library differences can cause a prompt checksum mismatch. A mismatch stops installation. The patch does not add support for US discs.

## Controls at a glance

| Action | Xbox input |
| --- | --- |
| Aim and fire with a gun | LT and RT |
| Weapon wheel | LT without a gun or LB with a gun. Select with the right stick. |
| Lock on and grab unarmed | Hold LB, then add RB |
| Choke | Stay grabbed and click both stick buttons. Hold both in. |
| Garrote | Equip the wire, approach from behind and maintain the grab while holding both clicks |
| Twist | Hold the right stick button and tap D-pad up |
| Directional gestures | Use the D-pad during a lock or grab |

See the [full controls and recovery guide](Guide.txt) and [change log](CHANGELOG.md).

## Restore before updating

Run the same installer again and choose **Restore originals**. Keep the two adjacent `.gfr4-original` backups and `godfather-recomp/CommunityRepairs-v4.sha256`. Restoration checks the hashes before replacing files. An upstream update or manual rebuild can change those files. Keep the backups if verification fails.

## Development

[Build and review instructions](BUILDING.md) describe the installer and its two source profiles. [Testing notes](TESTING.md) cover known limits and useful bug reports. Changes were developed with assistance from OpenAI Codex. The original project and game rights holders have not endorsed this beta.

Credit and upstream terms are included in [NOTICE](NOTICE), [LICENSE](LICENSE), [third-party notices](THIRD_PARTY_NOTICES.md) and [Credits.txt](Credits.txt). Never upload game files, generated game code, memory dumps or built game executables in an issue.
