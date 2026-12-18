# Community Repairs 4.0 beta

This first public beta combines four local iterations.

- **Audio.** Identify additional RWAC mixer entry points from the local EU game. Use verified compiled routines for more of the workload, smooth short buffer underruns and adjust peak limiting. Under extreme load the resampler can briefly change pitch.
- **Xbox.** Draw separate armed and unarmed button layouts. Translate directional gestures and preserve simultaneous stick clicks through a grab. Move aiming and shooting to LT and RT with a firearm drawn. The English tutorial and reconnect text has been revised. Original videos or diagrams may retain PlayStation references.
- **Foot placement.** Restrict foot corrections to the expected character rig. Pause the solver during combat and vehicle transitions.
- **Rendering.** Honor polygon depth offsets. Resolve both sun maps with per-sample corrections, adaptive filtering and resolution-scaled depth bias. This may soften edges or increase GPU cost. It cannot fix duplicate geometry or extend shadow draw distance.
- **Street patrols.** Check the intended target, recent aggression and the line of fire in single player. Ordinary stray police bullets receive an additional civilian check. Scripted scenes and co-op are excluded. This is an experimental gameplay change.
- **Installer.** Choose the Reborn folder, rebuild locally, preserve original files and verify restoration. Xbox graphics are generated from draw instructions and the player's local atlas.

## Diagnostic switches

Set **GF_NEUTRAL=0** to disable the patrol adjustment, **GF_SHADOW_FIX=0** to disable the new shadow filter and scaled caster offsets, or **GF_POLYGON_OFFSET=0** to disable the added polygon offsets. Set the variables before launching. Change one at a time and restart between comparisons.
