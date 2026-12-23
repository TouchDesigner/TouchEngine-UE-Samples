# The .tox files

This page describes what each `.tox` receives, returns and does. For what you see in Unreal, read the [samples page](samples.md).

The files are in `Content/TouchEngineSample/ToxAssets`. They were saved with TouchDesigner 2025.33550.

**Contents**

* [Open a file](#open-a-file)
* [How the networks are built](#how-the-networks-are-built)
* [Components and parameters](#components-and-parameters)
* [TOPs](#tops)
* [CHOPs](#chops)
* [DATs](#dats)
* [Mixed](#mixed)
* [Niagara](#niagara)
* [Sync and nDisplay](#sync-and-ndisplay)
* [The Beam Foundry](#the-beam-foundry)

## Open a file

Drag a `.tox` into TouchDesigner and go inside it. It runs without Unreal: inputs have a stand-in value until something is connected.

To see the samples side by side, open `TouchDesigner/workspace.toe`. It links to the `.tox` files, except the one of The Beam Foundry.

After a change, save the component over the same file. In Unreal, press **Reset** on the bench to load it again. If you added or renamed an input, output or parameter, also reload the `.tox` in the TouchEngine component's Details panel.

## How the networks are built

- **Names** follow `type_purpose`, for example `noise_positions`.
- **Inputs** start with `in_`, **outputs** with `out_`. Blueprints use these names. The Beam Foundry is the exception: its outputs start with `top_` and `chop_`.
- **Boxes** group the operators by task, with a title and a short explanation. Every operator also has a comment.
- **Docked DATs**: a DAT that belongs to one operator, such as a shader or a callback, is docked under it. The shader of `glsl_dial` is `glsl_dial_pixel`.
- **CHOP networks, not Script CHOPs**: you can follow every value from operator to operator. Python callbacks only run when something happens, such as a pulse. The exceptions are benches 01 and 27, where the point is to slow down or break a frame.
- **Parameters** have help text: hold the pointer over one to read it. The **About** page of the component has a **Help** button that opens the documentation.

## Components and parameters

### UESample_Component_01_EnginePerform

Benches 01 and 02.

| | |
|---|---|
| Parameters | `Look` (integer: 0 ring, 1 waves), `Load` (float, ms of extra work), `Hostframe` (integer, -1 to use its own frame) |
| Outputs | `out_monitor` (TOP), `out_frame` (CHOP: frame, seconds, load), `out_perform` (CHOP: fps), `out_performTable` (DAT) |

`glsl_monitor` draws the picture and a timing mark that goes round once every 120 frames. `exec_load` waits `Load` milliseconds on every frame.

### UESample_Pars_01_SimpleParametersGetSet

Bench 03.

| | |
|---|---|
| Parameters | `Pan`, `Tilt`, `Dimmer` (float), `Stripes` (integer), `Gobo` (menu), `Colour` (colour), `Cue` (string), `Strike` (pulse) |
| Outputs | `out_beam` (CHOP: pan, tilt, dimmer, strike), `out_parameters` (DAT) |

`lag_moves` smooths the values, the way a moving head travels. `Strike` adds a flash.

### UESample_Pars_02_Parameters

Benches 04 and 05.

| | |
|---|---|
| Parameters | Page **Cue**: `Pattern` (menu), `Rate`, `Spread` (float), `Tint` (colour), `Mirror` (toggle), `Fire` (pulse), `Cuename` (string). Pages **All types**, **Second page** and **Sequences**: every other type. |
| Outputs | `out_bars` (CHOP: level, white, height; 12 samples), `out_parametersChop` (CHOP), `out_parametersDat` (DAT) |

`speed_phase` turns `Rate` into a running phase, so a new speed never makes the bars jump. Four short rows of CHOPs make the patterns, and `Pattern` picks one.

## TOPs

### UESample_TOP_01_SimpleTexturePassThrough

Bench 06. `in_texture` goes straight to `out_texture`.

### UESample_TOP_02_SimpleTexture

Bench 07. A still image, rippled by a noise in `displace_wave`. One output: `out_texture`.

### UESample_TOP_02b_SimpleTexture16BitFRBG

Bench 08.

| | |
|---|---|
| Parameters | `Low`, `High` (float), `Drift` (toggle) |
| Outputs | `out_gradient16` (16-bit float), `out_gradient8` (8-bit) |

One gradient. `level_quantize8` stores it in 8 bits, which leaves about 15 steps between `Low` and `High`.

### UESample_TOP_03_RenderTargetIn

Bench 09.

| | |
|---|---|
| Input | `in_camera` (TOP) |
| Parameters | `Effect` (toggle), `Amount` (float) |
| Output | `out_return` (TOP) |

`noise_displace` bends the picture in `displace_camera`. With `Effect` off, `switch_effect` passes the camera through.

### UESample_TOP_04_sRGB_RGB_Compare

Bench 10.

| | |
|---|---|
| Parameter | `Patch` (integer, 0 to 10) |
| Outputs | `out_image` (8-bit TOP), `out_pixel` (CHOP: r, g, b) |

A test card. `topto_pixel` reads the grey patch that `Patch` points at.

## CHOPs

### UESample_CHOP_01_Read

Bench 11. Four outputs, one for each common layout:

| Output | Channels | Samples |
|---|---|---|
| `out_simple` | 1 | 1 |
| `out_samples` | 1 | 600 |
| `out_trail` | 3 | 240 |
| `out_heads` | 3 (pan, tilt, dim) | 5, one for each head |

### UESample_CHOP_02_Write

Bench 12. The inputs `in_distance` (1 channel, 1 sample), `in_position` (tx, ty, tz, 1 sample) and `in_trail` (tx, ty, tz, 10 samples) come back as `out_distance`, `out_position` and `out_trail`. `lag_position` makes the position trail 0.4 seconds behind.

### UESample_CHOP_03_CHOPSoup

Bench 13.

| | |
|---|---|
| Inputs | `in_x`, `in_y` (CHOP, 1 sample each) |
| Outputs | `out_wave` (height, 12 samples), `out_xy` (the inputs, sent back) |

x sets how many cycles fit in `pattern_wave`, y how high they are.

### UESample_CHOP_04_SingleSampleChannels

Bench 14. `lfo_radius` makes 1,024 channels of one sample. Each starts a little later than the one before, so a wave runs through them. Output: `out_channels`.

### UESample_CHOP_05_PulseGenerateRandomPositions

Bench 15. `Generate` (pulse) holds a new seed for `noise_positions`. `filter_smooth` lets the points glide to their new places. Output: `out_positions` (tx, ty, tz, 100 samples).

### UESample_CHOP_06_PulseGenerateRandomPath

Bench 16.

| | |
|---|---|
| Parameters | `Resolution` (integer, samples in the path, 100 to 10,000), `Generate` (pulse) |
| Outputs | `out_path` (tx, ty, tz, all samples), `out_position` (tx, ty, tz, 1 sample) |

Three patterns make the path. `out_position` travels along it in 20 seconds.

### UESample_CHOP_07_RGBLight

Bench 17. Input `in_brightness`, parameter `Period`, output `out_rgb` (r, g, b, 1 sample). A slow noise makes the colour, and `math_brightness` multiplies it by the input.

## DATs

### UESample_DAT_01_SimpleScoring

Bench 18.

| | |
|---|---|
| Input | `in_players` (DAT, one name for each row) |
| Parameters | `Player` (integer, row of the player), `Points` (float), `Send`, `Reset` (pulse) |
| Outputs | `out_standings` (DAT, highest score first), `out_scores` (CHOP, one channel for each player) |

`table_scores` keeps the score. Two callbacks write to it: one when a new list of names arrives, one on **Send** and **Reset**.

## Mixed

### UESample_Mixed_01_SimpleBlendCubeTexture

Bench 19. `in_textureA` and `in_textureB` go into `cross_blend`, which follows the `Blend` parameter. Output: `out_blend`.

### UESample_Mixed_01b_SimpleBlendCubeTextureWFit

Bench 20. The same, plus `Fit` (toggle), which brings both pictures to 1280 x 720 first, and `out_size` (CHOP: width, height).

### UESample_Mixed_02_MoviePlayer

Bench 21.

| | |
|---|---|
| Parameters | `File`, `Play`, `Loop` (toggle), `Speed`, `Position` (float), `Seek` (pulse) |
| Outputs | `out_movie` (TOP), `out_state` (CHOP: seconds, length, playing, loop, width, height) |

The movie never runs by itself. `speed_playhead` counts the seconds, and the movie shows the frame at that time. That is why pausing, seeking and changing speed are all exact. Until `File` is set, a picture from the TouchDesigner installation stands in.

### UESample_Mixed_04_PointGenerator

Bench 22. Parameters `Count`, `Seed` and `Speed`. Output `out_points` (tx, ty, level; one sample for each light). `speed_time` turns `Speed` into a running time, so a new speed never makes the lights jump.

### UESample_Mixed_05_SpringData

Bench 23.

| | |
|---|---|
| Input | `in_trigger` (CHOP, 0 or 1) |
| Parameters | `Trigger` (pulse), `Stiffness`, `Damping` (float), `Reset` (pulse) |
| Outputs | `out_height` (1 sample), `out_trace` (80 samples, the last four seconds) |

`math_either` takes whichever trigger is up, `trigger_kick` pushes, and `spring_ball` swings.

### UESample_Mixed_06_ErroringTox

Bench 27. `Mode` (menu) makes a frame fail with a Python error, or take half a second. `out_heartbeat` changes on every healthy frame.

## Niagara

All outputs are 32-bit float textures with one point in each texel. Alpha is 1 where there is a point.

### UESample_Niagara_01

Bench 24. Reads `banana.ply` from the TouchDesigner installation. Parameter `Turn` (radians a second). Outputs `out_positions`, `out_normals` and `out_colors`, each 256 x 256.

### UESample_Niagara_02

Bench 25. `glsl_positions` holds 64 x 64 points of a rising plume. Parameters `Noise` (how far it breaks up) and `Flow` (how fast it moves). Output `out_positions`.

### UESample_Niagara_03_Spout

No bench. Receives a position texture over Spout from another TouchDesigner process on the same computer, and returns it as `out_positions`. Start `TouchDesigner/SpoutToNiagaraPlayground.toe` first.

## Sync and nDisplay

### UESample_Other_Sync

Bench 26. `in_frame` carries Unreal's frame number. `glsl_dial` draws it (`out_dial`), and `out_frame` sends it back. `Delay` makes it late on purpose.

### UESample_Other_nDisplay

No bench. Each node renders its own part of a picture (`Cropleft`, `Cropright`, from 0 to 1) at the `Time` that Unreal sends. `Resolution` is the size of the full picture. A split or late node shows as a break in the picture. Input `in_position`, outputs `out_image` and `out_state` (CHOP, the values the node used).

`TouchDesigner/workspaceEngine.toe` tests it without Unreal: two Engine COMPs each play one half of the picture.

## The Beam Foundry

`UESample_Show_BeamFoundry.tox` holds the whole light show. The [score](beam-foundry/score.md) describes the cues; this section describes the network.

| Output | Content |
|---|---|
| `top_glass` | 1120 x 800, 16-bit float: the picture across all 40 panes |
| `top_bars` | 128 x 9, 16-bit float: the light along each ceiling bar, from the stage to the back of the hall |
| `top_panes` | 40 x 1, 32-bit float: one pixel for each pane, added over the picture. Only programs 1 and 2 use it. |
| `chop_heads` | r, g, b, dimmer (0 to 1, a flash goes up to 2), pan, tilt, zoom; 52 samples, one for each head |
| `chop_bars` | r, g, b, dimmer (the light a bar gives to the room), drop (cm below the place where the bar hangs when it is raised); 9 samples, one for each ceiling bar |
| `chop_windows` | r, g, b; 3 samples: the average colour of the left, middle and right part of the picture. It drives the light that falls through each window. |
| `chop_room` | haze, house (the work lights) |
| `chop_clock` | seconds, beats, phase (0 to 1 over the whole show). The crowd sways with the phase. |

### From cue to light

1. **Show clock.** `speed_clock` counts the seconds. Everything else follows from that time, so the same time always gives the same picture.
2. **Cue sheet.** `table_cues` says what each group does and when. A few DATs replace its names with row numbers, because CHOPs only hold numbers.
3. **Which rows play.** For each group: the row that plays now, and the one before it for the crossfade.
4. **Hits.** `table_hits` holds the drum hits, bass steps and notes. Each kind fades out with its own time from `table_kinds`.
5. **Lights.** The `fixtures` component turns this into 52 heads and 9 bars.
6. **Glass.** `glsl_glass` draws the picture. Its uniforms come straight from CHOPs.
7. **Waves.** A drum hit crosses the glass, reaches the lamps, then runs along the ceiling. `glsl_waves` holds that one rule. `glsl_glass`, `glsl_lamps` and `glsl_bars` all share it, so the whole room moves as one. `glsl_flash` does the same for the flashes.
8. **Moves.** A real head needs time to turn, so light and movement are separate. Each group has two more rows playing: the position it goes to, and the one it comes from. A dark head leaves before its cue.

### How a look works

Inside `fixtures`, the network makes a set of signals for every light, such as `pan_side`, `tilt_swing` or `dim_snare`. `table_looks` has one row for each look and one column for each signal. Every signal is multiplied by the number in its column, and the results are added up.

So a look is a row of numbers. To make one, copy a row of `table_looks`, give it a new name, change the numbers, and use the name in `table_cues`. No code is needed. Add the row at the end of the table: the shaders know the glass scenes and the flash patterns by their row number (1 to 14).

The glass scenes are different: they are functions in `glsl_glass_main`.

To keep red beams red, avoid two things. The `hot_` columns mix a colour with white, which turns red into pink: keep them near 0 in a red look. A fade between red and blue is pink as well: set `fade` to 0 in `table_cues`, so that the colour changes on the beat.

`blink` works for the lamps only: at 1, every lamp of the look twinkles at random. It is dim, lights up on a sixteenth note, and fades over the next two.

The circles are looks too. Every beam goes through a ring in front of the windows: `ring` is its radius in cm, and `twist` is how far around the ring each beam is turned. 0 makes a tunnel, 0.25 weaves a circle, and 0.5 sends every beam through one point, a star. `two_rings` gives each side of the room its own ring.

### Tables

| Table | Content |
|---|---|
| `table_cues` | The cue sheet |
| `table_hits`, `table_kinds` | The hits, and how long each kind glows |
| `table_palette` | The colours, by name |
| `table_groups` | The groups of the cue sheet |
| `table_panes` | The place and size of each pane, for the flashes |
| `fixtures/table_looks` | The looks |
| `fixtures/table_fixtures` | The place of each light |

### Parameters

| Parameter | What it does |
|---|---|
| **Play**, **Speed**, **Loop** | Run the clock, change its speed, start again at the end |
| **Reset**, **Next Cue** | Go to the start, or to the next cue |
| **Position (s)**, **Go to Position** | Jump to a time |
| **Trim (s)** | Shift the lights against a sound that plays somewhere else. Positive makes them earlier. |
| **Program** (`Cue`) | 0 the show, 1 one fixture of each kind at a time, 2 everything in white with the work lights on, 3 black |
| **Master**, **Solo glass / heads / bars** | Dim everything, or show only some groups |
| **Flashes** | How strong and how many flashes chase over the panes, the lamps and the ceiling bars: 0 is off, 1 is the cue sheet, 2 is the most. The `flash` rows of `table_cues` choose the pattern. |
| **Fast Flashes** | The lights go dark between the hits of a drum fill. See the warning in the [score](beam-foundry/score.md#change-the-show). |
| **Glass Resolution** | 1 draws the glass at 1120 x 800, 2 and 3 at two and three times that size. Use more for films. |
