# Validation and open testing

## Checked during development

- Both source profiles were reconstructed against GitHub revisions b232dcb and 6d4ccca. Each of the 12 source inputs per profile was checked and each replacement result hashed.
- On the development build, the reconstructed modules' compiled code sections matched those in the local v4 build. The earlier installer test used a block-based glyph patch. The public beta replaces it with a local drawing script. The resulting atlas was byte-identical for both layouts on the development PC.
- In a build harness, the 6d4ccca profile compiled and linked using a combination of current source files, the current GPS module and the development installation's other objects, toolchain and game inputs. The newer profile needs testing on a clean, current Reborn installation.
- The mixer generator produced the expected C and header hashes. Neither generated file is distributed.
- The file replacement tests used temporary copies of the two affected files. Checks included original restoration, detection of an altered backup and an unknown atlas, and rollback when the second target was locked.
- Earlier local gameplay checks included heavy combat and pursuit audio, explosions, vehicle shadows, and both stick clicks during grabs. The simultaneous input checks used scripted button states. This beta still needs independent hardware and controller testing.

## Useful checks for volunteers

| Area | What to try |
| --- | --- |
| Installation | Record your Reborn version, Windows version and whether setup selected a source profile. Verify restoration before updating. |
| Audio | Listen during a high-heat pursuit and a firefight with explosions. Report crackle, gaps, pitch changes or latency. |
| Input | Use a physical Xbox controller. Try armed and unarmed prompts, gun triggers, weapon changes and both stick clicks during a grab. Test releasing either stick first. |
| Rendering | Drive between sunlight and shade. Look at tires, bumpers, nearby pedestrians, distant walls and frame time. |
| Movement | Check stairs, entering and leaving a car, then returning to a standing pose after combat. |
| Police | Distinguish a targeted shot from crossfire. Record whether the civilian was armed or had attacked anyone. |

[Open a community issue](https://github.com/Crypt0Boi/Godfather-Reborn-Community-Repairs/issues/new) with steps, expected and actual behavior, CPU, GPU, driver and relevant settings. Remove names and local paths from diagnostics. Never attach game files, saves, memory dumps, generated source or game executables.
