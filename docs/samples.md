# Samples documentation

The project opens on a small gallery, `L_TouchEngineSamples`. It has 27 benches in eight wings, and a large hall with a light show. Each bench shows one thing the plugin can do.

![A wing of the gallery](assets/samples/gallery.jpg)

**Contents**

* [Move around and use a bench](#move-around-and-use-a-bench)
* [Find a sample's files](#find-a-samples-files)
* [The benches](#the-benches)
* [The Beam Foundry](#the-beam-foundry)
* [Settings shared by the samples](#settings-shared-by-the-samples)
* [Files without a bench](#files-without-a-bench)

## Move around and use a bench

Press Play, then:

| Key | Action |
|---|---|
| W A S D or arrow keys, mouse | Walk and look |
| Shift | Sprint |
| Space | Jump |
| E or left click | Use the control you are looking at. Hold it to drag a slider or a pad. |

A gamepad works too: left stick to walk, right stick to look, left stick click to sprint, bottom button to jump, left button to use.

A prompt says what each control does. A map in the lobby lists the wings.

The right side of every panel is the same:

| Control | What it does |
|---|---|
| Light | Shows whether the `.tox` is off, loading, live or failed. |
| Start / Stop | Loads or unloads the bench's TouchEngine component. |
| Reset | Puts the controls back and loads the `.tox` again. |
| Inspect | Opens a card with the inputs, the `.tox`, the outputs and the Blueprint. |

![The Inspect card](assets/samples/inspect.jpg)

Nothing loads until you press Start. The first load takes a few seconds.

## Find a sample's files

| What | Where (from the repository root) |
|---|---|
| `.tox` files | `Content/TouchEngineSample/ToxAssets` |
| Sample Blueprints | `Content/TouchEngineSample/Blueprints` |
| Level, benches, materials and the show | `Content/TouchEngineSamples` |
| TouchDesigner projects (`.toe`) | `TouchDesigner` |

> ⚠️ The two folders have similar names: `TouchEngineSample` holds the samples, `TouchEngineSamples` holds the gallery around them.

In the Outliner, the benches are in the `Gallery` folder, with one subfolder for each wing. To read a sample's Blueprint, press Inspect on its bench to get the name, or find it below. All sample Blueprints derive from `BP_TE_Base`, which holds the TouchEngine component and the code they share: loading, prompts, sliders and screens.

The Blueprints explain themselves:

- Point at a Blueprint in the Content Browser to read what it is for.
- Every graph has comments.
- Functions and variables have a tooltip in the **My Blueprint** panel. Variables are grouped: **Controls** are the values set on the bench, **Live values** come from TouchEngine or change by themselves, and **Parts**, **Screens** and **Materials** are what the Blueprint moves or draws on.

To open the `.tox` of a sample, select its actor and look at **Tox Asset** in the Details panel, or drop the file listed below in TouchDesigner. The [.tox files page](tox-files.md) lists the inputs, parameters and outputs of each one, and explains how the networks are built.

The inputs and outputs of the `.tox` files start with `in_` and `out_`. The Blueprint nodes use the same names.

## The benches

| | Bench | Sample |
|---|---|---|
| 01 | [First light](#01---first-light) | Components 01 · Base |
| 02 | [Cook modes](#02---cook-modes) | Components 02 · Sync Modes |
| 03 | [Focus a beam](#03---focus-a-beam) | Parameters 01 · Simple Get / Set |
| 04 | [Build a cue](#04---build-a-cue) | Parameters 02 · All supported types |
| 05 | [Trace a cue](#05---trace-a-cue) | Parameters 02B · CHOP and DAT outputs |
| 06 | [Texture passthrough](#06---texture-passthrough) | TOPs 01 · Texture Passthrough |
| 07 | [One texture, many panels](#07---one-texture-many-panels) | TOPs 02 · Simple Texture |
| 08 | [Light in 16-bit](#08---light-in-16-bit) | TOPs 02B · Simple Texture, 16-bit |
| 09 | [Live camera return](#09---live-camera-return) | TOPs 03 · Render Target |
| 10 | [Compare color spaces](#10---compare-color-spaces) | TOPs 04 · sRGB / RGB Compare |
| 11 | [A wave of light](#11---a-wave-of-light) | CHOPs 01 · Read from CHOPs |
| 12 | [Follow the performer](#12---follow-the-performer) | CHOPs 02 · Write to CHOPs |
| 13 | [Shape the wave](#13---shape-the-wave) | CHOPs 03 · CHOP Soup |
| 14 | [1,024 channels](#14---1024-channels) | CHOPs 04 · Single Sample Channels |
| 15 | [Scatter 100 lights](#15---scatter-100-lights) | CHOPs 05 · Random Positions |
| 16 | [Generate a camera path](#16---generate-a-camera-path) | CHOPs 06 · Random Path |
| 17 | [Drive an RGB light](#17---drive-an-rgb-light) | CHOPs 07 · Channel to Light |
| 18 | [Live leaderboard](#18---live-leaderboard) | DATs 01 · Scoring Setup |
| 19 | [Blend two textures](#19---blend-two-textures) | Mixed 01 · Blend Cube Texture |
| 20 | [Fit before blending](#20---fit-before-blending) | Mixed 01B · Blend with Fit |
| 21 | [Play a movie](#21---play-a-movie) | Mixed 02 · Movie Player |
| 22 | [Seed a light field](#22---seed-a-light-field) | Mixed 04 · Point Generator |
| 23 | [Trigger a spring](#23---trigger-a-spring) | Mixed 05 · Spring |
| 24 | [Render a point cloud](#24---render-a-point-cloud) | Niagara 01 · Point cloud |
| 25 | [Sculpt with noise](#25---sculpt-with-noise) | Niagara 02 · Noise TOP particles |
| 26 | [Match the frames](#26---match-the-frames) | Sync 01 · Frame sync |
| 27 | [Recover from an error](#27---recover-from-an-error) | Mixed 06 · Erroring .tox (extra) |

### Components

#### 01 - First light

*Components 01 · Base*

The smallest complete sample: load a `.tox`, get its texture and show it on a screen. The panel shows the frame TouchEngine is on and how many frames a second it makes, which has its own rate: TouchEngine runs in a separate process.

![First light](assets/samples/bench_01.jpg)

- **Try:** Stop and Start the exhibit, and watch the frame count begin again.
- **Look at:** `out_monitor` is the picture. `out_frame` and `out_perform` are CHOPs. `out_performTable` holds the same performance data as a DAT; no Blueprint reads it yet, so it is a good first exercise.
- **Files:** `BP_UESample_Component_01_EnginePerform`, `UESample_Component_01_EnginePerform.tox`

#### 02 - Cook modes

*Components 02 · Sync Modes*

Three components load the same `.tox`, each with its own **Cook Mode**. Every picture carries the number of the Unreal frame that asked for it, so the bench can measure how many frames late each monitor is: **Synchronized** is 0, **Delayed Synchronized** is at most 1, and **Independent** varies.

![Cook modes](assets/samples/bench_02.jpg)

- **Try:** Raise **WORK PER ENGINE FRAME**. Synchronized makes Unreal wait, so the frame rate of the whole project drops. Press **FREEZE** to compare the three pictures.
- **Look at:** The two synchronized components have a **TE Frame Rate** of 240, above Unreal's own rate; below it, some frames bring nothing new. FREEZE uses **Keep Frame Texture**, because the textures TouchEngine returns are reused for later frames. See the [sync modes page](https://github.com/TouchDesigner/TouchEngine-UE/blob/UE5.9-Release/docs/sync-modes.md).
- **Files:** `BP_UESample_Component_02_CookModes`, `UESample_Component_01_EnginePerform.tox`

### Parameters

The [plugin's parameters page](https://github.com/TouchDesigner/TouchEngine-UE/blob/UE5.9-Release/docs/how-tos/work-with-Pars.md) lists how each TouchDesigner type maps to Unreal.

#### 03 - Focus a beam

*Parameters 01 · Simple Get / Set*

Sets parameters of the basic types with **Set TouchEngine Parameter**, and reads them back with **Get TouchEngine Parameter**. A small moving head follows them.

![Focus a beam](assets/samples/bench_03.jpg)

- **Try:** Drag on the **PAN / TILT** pad and the **DIMMER**, then open **Inspect** to see the values read back.
- **Look at:** `out_beam` returns the values after the `.tox` has smoothed them, so the head glides.
- **Files:** `BP_UESample_Pars_01_SimpleParametersGetSet`, `UESample_Pars_01_SimpleParametersGetSet.tox`

#### 04 - Build a cue

*Parameters 02 · All supported types*

One parameter of every supported type, on the `.tox`'s "All types" page, each set with the matching Unreal type. A few of them shape a row of twelve hanging light bars.

![Build a cue](assets/samples/bench_04.jpg)

- **Try:** Change **PATTERN** (a menu), **TINT** (a colour) and **MIRROR** (a toggle), then **FIRE** the cue (a pulse).
- **Look at:** A menu takes the index of the entry. A colour takes an array of floats.
- **Files:** `BP_UESample_Pars_02_Parameters`, `UESample_Pars_02_Parameters.tox`

#### 05 - Trace a cue

*Parameters 02B · CHOP and DAT outputs*

The same `.tox`, read the other way: the parameters come back as CHOP channels and as cells of a DAT.

![Trace a cue](assets/samples/bench_05.jpg)

- **Try:** Pick a **PARAMETER**, move its slider and compare the two columns.
- **Look at:** The CHOP gives numbers, the DAT gives text.
- **Files:** `BP_UESample_Pars_02_ParametersWOutpout`, `UESample_Pars_02_Parameters.tox`

### TOPs

The [plugin's TOPs page](https://github.com/TouchDesigner/TouchEngine-UE/blob/UE5.9-Release/docs/how-tos/work-with-TOPs.md) explains texture inputs, outputs and supported formats.

#### 06 - Texture passthrough

*TOPs 01 · Texture Passthrough*

Sends an Unreal texture into the `.tox` and shows what comes back on a curved screen.

![Texture passthrough](assets/samples/bench_06.jpg)

- **Try:** Press **PICTURE** for another texture, and **BYPASS** to show the source directly. The picture shouldn't change.
- **Look at:** A TOP input takes a Texture 2D or a render target. The screen is nine flat segments; each shows its own part of one texture.
- **Files:** `BP_UESample_TOP_01_SimpleTexturePassThrough`, `UESample_TOP_01_SimpleTexturePassThrough.tox`

#### 07 - One texture, many panels

*TOPs 02 · Simple Texture*

One TouchDesigner texture spread over seven separate fins.

![One texture, many panels](assets/samples/bench_07.jpg)

- **Try:** Press **UV GUIDES** to see which slice of the texture each fin shows.
- **Look at:** One output feeds seven material instances. Only their UV offset and scale differ.
- **Files:** `BP_UESample_TOP_02_SimpleTexture`, `UESample_TOP_02_SimpleTexture.tox`

#### 08 - Light in 16-bit

*TOPs 02B · Simple Texture, 16-bit*

The same dark gradient twice: in 16-bit float and in 8-bit.

![Light in 16-bit](assets/samples/bench_08.jpg)

- **Try:** Drag **STRETCH THE CONTRAST** until bands appear in the 8-bit gradient.
- **Look at:** The 16-bit texture needs a **Linear Color** sampler in its material.
- **Files:** `BP_UESample_TOP_02_SimpleTexture16bit`, `UESample_TOP_02b_SimpleTexture16BitFRBG.tox`

#### 09 - Live camera return

*TOPs 03 · Render Target*

A Scene Capture films an object into a render target. TouchDesigner displaces the picture and sends it back.

![Live camera return](assets/samples/bench_09.jpg)

- **Try:** Move **DISPLACE**, or switch the **EFFECT** off to compare the return with the camera feed.
- **Look at:** The order matters: the Blueprint moves the object, captures it, then sends the render target.
- **Files:** `BP_UESample_TOP_03_RenderTargetIn`, `UESample_TOP_03_RenderTargetIn.tox`

#### 10 - Compare color spaces

*TOPs 04 · sRGB / RGB Compare*

One 8-bit texture, read as sRGB on the left and as linear on the right.

![Compare color spaces](assets/samples/bench_10.jpg)

- **Try:** Drag the **WIPE** across the test card, and press **PATCH** to read the next grey patch.
- **Look at:** If a TouchDesigner picture looks washed out or too dark in Unreal, this difference is usually why.
- **Files:** `BP_UESample_TOP_04_sRGB_RGB_Compare`, `UESample_TOP_04_sRGB_RGB_Compare.tox`

### CHOPs

The [plugin's CHOPs page](https://github.com/TouchDesigner/TouchEngine-UE/blob/UE5.9-Release/docs/how-tos/work-with-CHOPs.md) describes the CHOP nodes.

#### 11 - A wave of light

*CHOPs 01 · Read from CHOPs*

Reads a CHOP with three channels (`pan`, `tilt`, `dim`) of five samples. Sample *i* drives moving head *i*.

![A wave of light](assets/samples/bench_11.jpg)

- **Try:** Press **SOLO** to step through the heads and see the sample each one uses.
- **Look at:** **Inspect** also shows the three other outputs: one channel of one sample, one channel of 600 samples, and three channels of 240 samples. **Read Sample** in `BP_TE_Base` reads a value safely while a CHOP is still empty.
- **Files:** `BP_UESample_CHOP_01_Read`, `UESample_CHOP_01_Read.tox`

#### 12 - Follow the performer

*CHOPs 02 · Write to CHOPs*

Sends your position in the gallery to three CHOP inputs of different shapes.

![Follow the performer](assets/samples/bench_12.jpg)

- **Try:** Press **TRACK** and walk around. The ivory marker is what Unreal sends, the orange one is what comes back 0.4 seconds later, and the dots are your trail.
- **Look at:** The Blueprint shows how to build the CHOP and CHOP Channel structures.
- **Files:** `BP_UESample_CHOP_02_Write`, `UESample_CHOP_02_Write.tox`

#### 13 - Shape the wave

*CHOPs 03 · CHOP Soup*

Two single values go in, and one channel of twelve samples comes back to set the height of twelve rods.

![Shape the wave](assets/samples/bench_13.jpg)

- **Try:** Press anywhere on the **XY PAD**.
- **Look at:** The input and output of a `.tox` don't need the same layout.
- **Files:** `BP_UESample_CHOP_03_CHOPSoup`, `UESample_CHOP_03_CHOPSoup.tox`

#### 14 - 1,024 channels

*CHOPs 04 · Single Sample Channels*

1,024 channels of one sample each. Every channel sets how far one cube sits from the centre.

![1,024 channels](assets/samples/bench_14.jpg)

- **Try:** Move the **CHANNEL** slider to pick a cube and read its value.
- **Look at:** With this many channels, break the CHOP structure and loop over the arrays by reference, instead of calling **Get Channel** for each one.
- **Files:** `BP_UESample_CHOP_04_SingleSampleChannels`, `UESample_CHOP_04_SingleSampleChannels.tox`

#### 15 - Scatter 100 lights

*CHOPs 05 · Random Positions*

Three channels (`tx`, `ty`, `tz`) of 100 samples place 100 cubes.

![Scatter 100 lights](assets/samples/bench_15.jpg)

- **Try:** Press **GENERATE**: a pulse parameter makes the `.tox` pick new positions, and the cubes glide there.
- **Look at:** The cubes are instances of one mesh.
- **Files:** `BP_UESample_CHOP_05_PulseGenerateRandomPositions`, `UESample_CHOP_05_PulseGenerateRandomPositions.tox`

#### 16 - Generate a camera path

*CHOPs 06 · Random Path*

The `.tox` makes a path. Unreal draws it as beads and moves a chrome sphere along it.

![Generate a camera path](assets/samples/bench_16.jpg)

- **Try:** Change **RESOLUTION**, the number of samples in the path, then **GENERATE** a new one.
- **Look at:** `out_path` is the whole path. `out_position` is only where the sphere is now.
- **Files:** `BP_UESample_CHOP_06_PulseGenerateRandomPath`, `UESample_CHOP_06_PulseGenerateRandomPath.tox`

#### 17 - Drive an RGB light

*CHOPs 07 · Channel to Light*

Three channels of one sample set the colour of a real Unreal light.

![Drive an RGB light](assets/samples/bench_17.jpg)

- **Try:** Move **BRIGHTNESS**: Unreal sends it as a CHOP, and the colours come back dimmer or brighter.
- **Look at:** A single value can go straight into the value pin of **Set TouchEngine Input**.
- **Files:** `BP_UESample_CHOP_07_RGBLight`, `UESample_CHOP_07_RGBLight.tox`

### DATs

The [plugin's DATs page](https://github.com/TouchDesigner/TouchEngine-UE/blob/UE5.9-Release/docs/how-tos/work-with-DATs.md) describes the DAT nodes.

#### 18 - Live leaderboard

*DATs 01 · Scoring Setup*

A scoreboard whose logic is Python in the `.tox`. Unreal sends the names as a DAT, and gets back a sorted table.

![Live leaderboard](assets/samples/bench_18.jpg)

- **Try:** Pick a **DRIVER** and give or take points. The board sorts itself.
- **Look at:** Row 0 of the table is the header. The Blueprint sets **Player** and **Points**, then pulses **Send**; all three arrive in the same frame.
- **Files:** `BP_UESample_DAT_01_SimpleScoring`, `UESample_DAT_01_SimpleScoring.tox`

### Mixed

Several types of data together.

#### 19 - Blend two textures

*Mixed 01 · Blend Cube Texture*

Two textures and a **Blend** parameter go in, one blended texture comes back.

![Blend two textures](assets/samples/bench_19.jpg)

- **Try:** Drag **BLEND**, or press **SWEEP** to move it automatically.
- **Look at:** Both pictures are the same size here. The next bench shows what happens when they aren't.
- **Files:** `BP_UESample_Mixed_01_SimpleBlendCubeTexture`, `UESample_Mixed_01_SimpleBlendCubeTexture.tox`

#### 20 - Fit before blending

*Mixed 01B · Blend with Fit*

The same Blueprint with pictures of different sizes.

![Fit before blending](assets/samples/bench_20.jpg)

- **Try:** Switch **FIT** off and on while you blend, and watch the output size above the cube.
- **Look at:** With **FIT** on, a Fit TOP brings both pictures to one size first.
- **Files:** `BP_UESample_Mixed_01_SimpleBlendCubeTexture`, `UESample_Mixed_01b_SimpleBlendCubeTextureWFit.tox`

#### 21 - Play a movie

*Mixed 02 · Movie Player*

Controls a Movie File In TOP from Unreal: file, play, loop and position.

![Play a movie](assets/samples/bench_21.jpg)

- **Try:** Hold and drag **SCRUB**, or press **CLIP** for the other film.
- **Look at:** The Blueprint builds a full path to the clips in `ToxAssets/media`. The time bar shows the player's own state (`out_state`), not the last button you pressed.
- **Files:** `BP_UESample_Mixed_02_MoviePlayer`, `UESample_Mixed_02_MoviePlayer.tox`

#### 22 - Seed a light field

*Mixed 04 · Point Generator*

Plants hundreds of small lights from CHOP samples. TouchEngine sets where they stand and how bright they are.

![Seed a light field](assets/samples/bench_22.jpg)

- **Try:** Change the number of **LIGHTS**, or plant a **NEW SEED**. **SEED 1** always gives the same field again.
- **Look at:** CHOP samples are read on the CPU. For thousands of points, use a texture, as the Niagara benches do.
- **Files:** `BP_UESample_Mixed_04_PointGenerator`, `UESample_Mixed_04_PointGenerator.tox`

#### 23 - Trigger a spring

*Mixed 05 · Spring*

A Spring CHOP moves a ball, and a graph shows the last four seconds.

![Trigger a spring](assets/samples/bench_23.jpg)

- **Try:** Start it with **PULSE** (a parameter) or **CHOP** (an input), then change the **DAMPING**.
- **Look at:** The CHOP trigger is held at 1 for a tenth of a second: a value sent for only one frame is easy to miss.
- **Files:** `BP_UESample_Mixed_05_Spring`, `UESample_Mixed_05_SpringData.tox`

### Niagara

These benches send positions as 32-bit float textures. Each texel is one point, so Niagara reads them on the GPU.

#### 24 - Render a point cloud

*Niagara 01 · Point cloud*

A scan becomes three textures: positions, normals and colours. The three small screens show them as they arrive.

![Render a point cloud](assets/samples/bench_24.jpg)

- **Try:** Change **POINT SIZE**, then **SCATTER** the banana into the room and put it back together.
- **Look at:** The particle system is `NS_ScanCloud`. It uses nearest filtering: a mix of two neighbouring texels would be a point that doesn't exist. The scan, `banana.ply`, comes from the samples folder of the TouchDesigner installation.
- **Files:** `BP_UESample_Niagara_01`, `UESample_Niagara_01.tox`

#### 25 - Sculpt with noise

*Niagara 02 · Noise TOP particles*

A 64 x 64 Noise TOP places 4,096 particles.

![Sculpt with noise](assets/samples/bench_25.jpg)

- **Try:** **NOISE IN TOUCHDESIGNER** changes the texture. **DRIFT IN NIAGARA** adds motion that TouchEngine doesn't know about.
- **Look at:** The particle system is `NS_TexturePoints`.
- **Files:** `BP_UESample_Niagara_02`, `UESample_Niagara_02.tox`

### Sync

#### 26 - Match the frames

*Sync 01 · Frame sync*

Unreal draws the top half of a dial and TouchEngine the bottom half, both from the same frame number. In **Synchronized** mode the two halves form one unbroken dial. The card counts the frames that matched in a row.

![Match the frames](assets/samples/bench_26.jpg)

- **Try:** Raise **TEST DELAY** to make TouchEngine late on purpose, and see the dial break. **HOLD** stops on one frame, and **STEP** moves one frame further.
- **Look at:** The Blueprint sends `in_frame` in **On Start Frame** and reads the result in **On End Frame**. In Synchronized mode, that event belongs to the frame just sent. **Input Buffer Limit** is 1 and **TE Frame Rate** is 240.
- **Files:** `BP_UESample_Other_Sync`, `UESample_Other_Sync.tox`

### Errors

This bench is in the Mixed wing.

#### 27 - Recover from an error

*Mixed 06 · Erroring .tox (extra)*

A `.tox` that breaks on purpose, and a board that shows how the Blueprint notices.

![Recover from an error](assets/samples/bench_27.jpg)

- **Try:** Press **SCRIPT ERROR** or **SLOW COOK**, read the board, then press **NO FAULT**.
- **Look at:** **On End Frame** reports **Is Successful** and **Result**. After a script error, the result is still Success and the last value stays, so also check that the values keep changing. Details are in the Message Log, category **TouchEngine**. This bench raises errors only when you ask for them.
- **Files:** `BP_UESample_Mixed_06_ErroringTox`, `UESample_Mixed_06_ErroringTox.tox`

## The Beam Foundry

The large hall next to the lobby shows a complete use of the plugin: one `.tox` drives a whole light rig.

![The Beam Foundry](assets/samples/show_beams.jpg)

`UESample_Show_BeamFoundry.tox` plays a 65-second cue sheet and sends:

| Output | Drives |
|---|---|
| `top_glass` | The picture across all 40 panes of glass |
| `top_bars` | The light along the 9 ceiling bars, one row each |
| `top_panes` | Single panes, one pixel each. Only the test programs use it. |
| `chop_heads` | 52 moving heads: colour, level, pan, tilt and zoom |
| `chop_bars` | 9 ceiling bars: the light they give to the room, and their height |
| `chop_windows` | The light that falls through the three windows |
| `chop_room` | The haze in the beams and the work lights |
| `chop_clock` | The time of the show. The crowd sways with it. |

Use the pedestal in the middle of the hall:

| Control | What it does |
|---|---|
| Start / stop | Loads or unloads the show. |
| Next cue | Jumps to the next cue of the sheet. |
| Master | Dims everything: 100, 75, 50, then 25%. |
| Solo | Shows only the glass, the heads or the bars. You can combine them. |

![The warm light floods the glass](assets/samples/show_glass.jpg)

Each control sets one custom parameter of the `.tox`, so you can run and edit the whole show in TouchDesigner without Unreal. The [score](beam-foundry/score.md) lists every cue and explains how to change them.

The **Program** parameter also has a wiring test that lights one fixture of each kind at a time.

The **Flashes** parameter sets how many panes, lamps and pieces of the ceiling bars flash: 0 is none, 1 is the normal show, 2 is the most.

> ⚠️ The show has flashing lights. Single panes and lamps flash up to eight times a second. Large parts of the picture flash at most 2.5 times a second, and at most three times a second with **Flashes** at 2. **Fast Flashes** goes beyond that.

The Blueprints are in `Content/TouchEngineSamples/Show/BeamFoundry`:

| Blueprint | What it is |
|---|---|
| `BP_Show_BeamFoundry` | Loads the `.tox` and passes its outputs to everything else |
| `BP_MovingHead`, `BP_LedBar` | The lights |
| `BP_ShowCrowd` | The performer and 98 people, as instances of 14 meshes. The material makes them sway a little. |
| `BP_ShowPedestal` | The control panel |

The lamps were modelled for this project. The people are made from [MakeHuman](http://www.makehumancommunity.org/) meshes, clothes and hair (CC0).

## Settings shared by the samples

- **Input Buffer Limit** is 1 in every sample. The plugin's default is 10. In **Independent** mode, a long queue makes the result late: when Unreal is as fast as TouchEngine, the queue stays full and the picture arrives several frames after the input. With 1, TouchEngine always works on the newest input. Keep a longer queue if every input must be processed.
- **TE Frame Rate** is 60, except for the synchronized components of benches 02 and 26, where it is 240.
- **Cook timed-out** can appear once in the log when a `.tox` starts. It does no harm. See the [FAQ](FAQ.md#the-log-says-a-cook-timed-out-when-a-sample-starts).

## Files without a bench

| File | Notes |
|---|---|
| `UESample_Niagara_03_Spout.tox`, `TouchDesigner/SpoutToNiagaraPlayground.toe` | A Spout to Niagara experiment. |
| `UESample_Other_nDisplay.tox`, `TouchDesigner/workspaceEngine.toe` | For nDisplay setups. The `.toe` plays both halves of the picture side by side with Engine COMPs, without Unreal. |
| `NS_TouchEngineNiagara`, `NS_TouchEngineNiagaraPassThrough` | The earlier Niagara systems: one particle per pixel of a position texture. `NS_ScanCloud` and `NS_TexturePoints` are the versions the benches use. |

> 💡 If something isn't clear, ask on the [TouchDesigner forum](https://forum.derivative.ca/) so the answer helps everyone.
