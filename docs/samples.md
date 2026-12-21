# Samples documentation

Each sample pairs a `.tox` file with a Blueprint that loads it in a TouchEngine component. Matching samples have matching names: for example, `UESample_CHOP_01_Read.tox` is loaded by `BP_UESample_CHOP_01_Read`.

| What | Where (from the repository root) |
|---|---|
| `.tox` files | `Content/TouchEngineSample/ToxAssets` |
| Blueprints | `Content/TouchEngineSample/Blueprints` |
| Level with all the samples | `Content/FirstPersonCPP/Maps/TouchEngineUESamp.umap` (opens when the project starts) |

The Blueprints are commented: open them in Unreal to study them. This page explains what each sample shows. Only the first sample's Blueprint is described in detail; the other sections cover what is specific to each sample.

> 💡 If something isn't clear, ask on the [TouchDesigner forum](https://forum.derivative.ca/) so the answer helps everyone.

**Contents**

* [Find a sample's .tox and Blueprint](#find-a-samples-tox-and-blueprint)
* [Engine Component](#engine-component): Base, Cook Modes
* [Parameters](#parameters): 01 Simple Get / Set, 02 All supported types, 02b Parameters with CHOP / DAT outputs
* [TOPs](#tops): 01 Texture Passthrough, 02 Simple Texture, 02b Simple Texture 16-bit, 03 Render Target, 04 sRGB / RGB Compare
* [CHOPs](#chops): 01 Read, 02 Write, 03 CHOP Soup, 04 Single Sample Channels, 05 Pulse Random Positions, 06 Pulse Random Path, 07 Channel to Light
* [DATs](#dats): 01 Scoring Setup
* [Mixed](#mixed): 01 Blend Cube Texture, 01b Blend Cube Texture with Fit, 02 Movie Player, 04 Point Generator, 05 Spring, 06 Erroring Tox
* [Niagara](#niagara): 01, 02
* [Other](#other): Sync
* [Files without a placed sample](#files-without-a-placed-sample)

## Find a sample's .tox and Blueprint

The level is organized so that you can match each object with its `.tox` and Blueprint. Look at the **Outliner** when you first open the project: each sample actor is named after its Blueprint.

Every sample is an actor with a TouchEngine component.

![Find .tox and BPs](assets/samples/intro_find_tox.png?raw=true "Find .tox and BPs")

In the screenshot above:

1. Click a sample actor in the viewport (1), or select it in the Outliner (2).
2. To open its Blueprint, double-click it in the Outliner (2), or click the Blueprint name in blue (3). You can also right-click the actor and browse to the Blueprint asset in the Content Browser.
3. To find its `.tox`, look at the Details panel (4). With the actor or its TouchEngine component selected, find the **Tox Asset** property in the TouchEngine Component section.

Double-click the Tox Asset to see the path of its `.tox` file:

![Tox Asset and .tox path](assets/samples/intro_tox_asset_path.png?raw=true "Tox Asset and .tox path")

## Engine Component

### Base

`BP_UESample_Component_01_EnginePerform` shows how to load a `.tox` in a TouchEngine component.

The `.tox` outputs all the data from a Perform CHOP, which shows that TouchEngine runs in its own process. A pulsing circle is driven by a Beat CHOP, and the current frame and absolute frame of the Timeline CHOP are written into the TOP output.

![TOX](assets/samples/01_EnginePerform_01.png?raw=true "EnginePerform .tox content.")

The `.tox` has three outputs based on the same Perform CHOP data: a TOP, a CHOP and a DAT. The Blueprint uses only the TOP, `top_performData`. You can edit the Blueprint, or create a new one, to try the other two.

#### The Blueprint in detail

Sample actors are named after their Blueprint, which starts with `BP_UESample_`.

![TOX](assets/samples/01_EnginePerform_02.png?raw=true "EnginePerform in World Outliner.")

Click **Edit BP_UESample_[sample name]** in the Outliner, or select the actor and look at the Details panel.

![TOX](assets/samples/01_EnginePerform_03.png?raw=true "EnginePerform BP_TE_ in Details Panel.")

The Details panel shows the TouchEngine component with the `.tox`'s parameters, inputs (CHOPs, DATs, TOPs) and outputs.

![TOX](assets/samples/01_EnginePerform_04.png?raw=true "EnginePerform TouchEngine component details in Details Panel.")

**Edit BP_UESample_[sample name]** opens the Blueprint editor. Select the TouchEngine component to see the same settings, parameters, inputs and outputs in its Details panel.

![TOX](assets/samples/01_EnginePerform_05.png?raw=true "EnginePerform blueprint editing window view.")

The Blueprint gets the output with **Get TouchEngine Output** and the output name `o/top_performData`. The result is a TOP, which Unreal calls a Texture. **Set Texture Parameter Value** applies it to a Dynamic Material Instance on a plane. In Play mode, the plane shows the TOP output of the `.tox`.

### Cook Modes

The second part of this sample uses the same Blueprint in three actors, each with a different **Cook Mode**: Independent, Synchronized and Delayed Synchronized. Compare how each mode behaves. The [plugin's sync modes page](https://github.com/TouchDesigner/TouchEngine-UE/blob/UE5.9-Release/docs/sync-modes.md) explains the differences.

![TOX](assets/samples/01_EnginePerform_06.png?raw=true "EnginePerform ToggleButton loader details panel.")

#### Loader buttons

Most samples have a `ToggleButton_Loader` object next to them, which uses `BP_ToggleButton_Loader`. In Play mode, shoot the button to load or unload the `.tox` of the actors it references. In the editor, its **FIRE FROM EDITOR** button in the Details panel does the same, if the component has **Allow Running In Editor** enabled. In the Cook Modes example, one button references the three actors.

## Parameters

### 01 - Simple Parameters Get / Set

`BP_UESample_Pars_01_SimpleParametersGetSet` shows how to set and read the basic parameter types from a Blueprint, with **Set TouchEngine Parameter** and **Get TouchEngine Parameter**.

The values are printed on screen. Change the parameters in the Details panel to see them update.

### 02 - Parameters, all supported types

`BP_UESample_Pars_02_Parameters` is similar to the previous sample, but uses every supported parameter type. The [plugin's parameters page](https://github.com/TouchDesigner/TouchEngine-UE/blob/UE5.9-Release/docs/how-tos/work-with-Pars.md) lists how each TouchDesigner type maps to Unreal.

### 02b - Parameters with CHOP / DAT outputs

`BP_UESample_Pars_02_ParametersWOutpout` uses the same `.tox` and a Blueprint close to sample 02. It also reads a CHOP output and a DAT output. Inside the `.tox`, a Parameter CHOP and a Parameter DAT send out the same parameter values that you set.

## TOPs

> 💡 The [plugin's TOPs page](https://github.com/TouchDesigner/TouchEngine-UE/blob/UE5.9-Release/docs/how-tos/work-with-TOPs.md) explains texture inputs, outputs and supported formats.

### 01 - Texture Passthrough

`BP_UESample_TOP_01_SimpleTexturePassThrough` sends a texture through TouchEngine and applies the result to a material. The [Engine Component](#engine-component) sample uses a similar setup for its TOP output.

When the sample loads, it shows the TouchDesigner Jellybeans. Assign an Unreal texture to the TOP input in the Details panel to see it pass through TouchEngine.

### 02 - Simple Texture

`BP_UESample_TOP_02_SimpleTexture` gets a texture generated in TouchEngine and uses it in Unreal.

### 02b - Simple Texture 16-bit

`BP_UESample_TOP_02_SimpleTexture16bit` is the same as sample 02, but the `.tox` (`UESample_TOP_02b_SimpleTexture16BitFRBG.tox`) outputs a 16-bit float texture.

Its material is different: because the texture isn't 8-bit, it uses a **Linear Color** sampler instead of the **Color** sampler used so far.

> ⚠️ **Texture types, bit depth and materials**
>
> Look at the material used in each sample that sends textures to TouchEngine, and especially in those that receive textures from it. Each material is set up for the content and the texture format it receives.
>
> When you import a texture asset, Unreal can pick a format that TouchEngine doesn't support. If that happens with one of your files, please open an issue on GitHub and attach the file in a `.zip`.
>
> TOP outputs are always converted to a texture that Unreal can use.

### 03 - Render Target

`BP_UESample_TOP_03_RenderTargetIn` sends a Render Target to TouchEngine.

A **SceneCaptureComponent2D** captures the scene from its point of view into the `RT_TouchEngine` Render Target, as 32-bit float RGBA. The Render Target is sent to TouchEngine, which distorts it and sends it back. The result is applied to the material of a plane.

### 04 - sRGB / RGB Compare

`BP_UESample_TOP_04_sRGB_RGB_Compare` helps compare textures sent with different formats or color spaces, or displayed with different materials. Use it to compare pixel values between sRGB and linear textures.

## CHOPs

> 💡 The CHOP Blueprints show several approaches and tips. Take some time to read their comments. The [plugin's CHOPs page](https://github.com/TouchDesigner/TouchEngine-UE/blob/UE5.9-Release/docs/how-tos/work-with-CHOPs.md) describes the CHOP nodes.

### 01 - Read from CHOPs

`BP_UESample_CHOP_01_Read` shows how to use the data of a CHOP output: multiple channels of one sample, one channel of many samples, and multiple channels of many samples.

### 02 - Write to CHOPs

`BP_UESample_CHOP_02_Write` shows how to build CHOP data, with CHOP and CHOP channel structures, and how to set several CHOP inputs. In Play mode, it sends the player's position to TouchEngine, which passes it through; the output is printed on screen.

### 03 - CHOP Soup

`BP_UESample_CHOP_03_CHOPSoup` mixes the previous samples. TouchEngine processes the data it receives and sends it back out in a different layout.

### 04 - Single Sample Channels

`BP_UESample_CHOP_04_SingleSampleChannels` uses many CHOP channels with one sample each.

In the event graph, **Get TouchEngine Output** returns a CHOP. Its 1024 channels of one sample each set the distance between the center of the shape and each satellite.

The data is passed to the **Set Satellite Distances** function of `BP_OrbiterCubes`, which creates the instances and sets their transforms. `BP_OrbiterCubes` is also used by CHOP samples 05 and 06 and by Mixed sample 04.

### 05 - Pulse Generate Random Positions

`BP_UESample_CHOP_05_PulseGenerateRandomPositions` uses three channels, `tx`, `ty` and `tz`, of 100 samples each.

When you hit the button, the Blueprint pulses the **Generate** parameter with **Set TouchEngine Parameter**. The `.tox` generates new positions, and a Filter CHOP smooths the change over one second. Unreal reads the positions with **Get TouchEngine Output**.

The returned CHOP is passed by reference to **Fill Pos Array**, which converts it into an array of transforms.

> 💡 **Fill Pos Array** shows the **Get Channel** node and the **Break** nodes.

### 06 - Pulse Generate Random Path

`BP_UESample_CHOP_06_PulseGenerateRandomPath` uses three channels, `tx`, `ty` and `tz`, with as many samples as the **Resolution** parameter. Pulsing **Generate** creates a new data set, and a Filter CHOP smooths the change over one second.

By default, only the `chop_currentPathPosition` output is used: it moves a sphere along a path. You can use `chop_pathData` with the technique shown in sample 05.

Inside the `.tox`, **Resolution** sets the length of several Pattern CHOPs, which make up the path. Pulsing **Generate** saves a new seed from `noise2` and passes it to the Pattern CHOPs as their number of cycles. An LFO CHOP set to Ramp then scrubs the path over time, through a Lookup CHOP.

### 07 - Channel to Light

`BP_UESample_CHOP_07_RGBLight` drives a light. The `chop_rgbBrightness` input sets its brightness, and the `chop_rgbOut` output, three channels (R, G, B) of one sample each, sets its color.

## DATs

### 01 - Scoring Setup

`BP_UESample_DAT_01_SimpleScoring` uses DATs and TouchDesigner's Python engine to build a scoring system. Unreal has its own tools for this; the point is to show logic written in TouchDesigner that Unreal can use directly.

The `.tox` also has a DAT input, which passes its values to a Touch Out DAT. It's only used for diagnostics. DAT inputs are arrays of strings, which become a single column.

#### Parameters

| Parameter | Type | Use |
|---|---|---|
| Players | String | A space-separated list of players. |
| Index to update | Int | Which player of the Players list to update. |
| Operator | Menu | The operation to run on that player. |
| Points | Int | The number of points to add or subtract. |
| Send | Pulse | Runs the operation. |
| Reset | Pulse | Resets all scores to 0. |

#### Outputs

- `dat_sortedDescScore`: a simple leaderboard, as a DAT.
- `chop_sortedDescScore`: a CHOP with one channel per player, named after the player. Each channel has one sample: the player's points.

#### Inside the .tox

The network is mostly DATs, with Parameter Execute callbacks. Each time **Send** is pulsed, a Python script reads the parameters of the COMP and adds or subtracts points. `dat_sortedDescScore` lists the players from best to worst score.

#### The Blueprint

This sample relies on the Details panel: set the parameters there.

When you shoot the button, the Blueprint pulses **Send**, and the `.tox` applies the operation set by the other parameters.

The Blueprint reads `o/dat_sortedDescScore` with **Get TouchEngine Output**, then calls its **Set Score Text** function. It loops over the rows and columns of the DAT with **Get Cell** and rebuilds the leaderboard as text objects. The best player is at the top.

## Mixed

### 01 - Blend Cube Texture

`BP_UESample_Mixed_01_SimpleBlendCubeTexture` uses two TOP inputs and a simple composite between TOP A and TOP B. The **Blend** parameter sets the blend factor.

Shoot the arrows on the sides of the box to raise or lower **Blend**. The **Update Blend Value** function sets it with **Set TouchEngine Parameter**. You can also assign Unreal textures to replace the default Banana and UV board textures.

### 01b - Blend Cube Texture with Fit

Same as sample 01, but the `.tox` (`UESample_Mixed_01b_SimpleBlendCubeTextureWFit.tox`) passes each texture through a Fit TOP. Without it, the blend "jumps" at the midpoint when the two textures have different resolutions.

### 02 - Movie Player

`BP_UESample_Mixed_02_MoviePlayer` relies on the palette's **movieEngine** component. The Blueprint mostly uses the texture output, as in the TOP samples. Use the exposed parameters to play other video files and control playback.

The Blueprint also binds most of the component's events (On Tox Started Loading, On Tox Loaded, On Tox Failed Load, On Tox Reset, On Tox Unloaded, On Start Frame, On End Frame), so it's a good place to see how they're used.

### 04 - Point Generator

`BP_UESample_Mixed_04_PointGenerator` uses the palette's **pointGenerator** to generate positions for as many points as the **Num Points** parameter. See the [pointGenerator documentation](https://docs.derivative.ca/Palette:pointGenerator) for details.

Change the parameters while playing to see their effect. The setup is similar to the CHOP samples that place spheres or cubes.

> ⚠️ This sample places the instances from CHOP samples. It's optimized, but it scales poorly and becomes inefficient with large data sets. For many points, look at the [Niagara](#niagara) samples, which sample a texture instead.

### 05 - Spring

`BP_UESample_Mixed_05_Spring` is based on one of the Spring CHOP snippets in TouchDesigner. The top level of the `.tox` exposes a trigger (**Spring Trigger**, a Pulse parameter) and several Spring CHOP parameters. A CHOP input can also trigger the spring effect.

Change the parameters while playing to see their effect.

There are two buttons, and both start the motion of the sphere. One sends CHOP data that briefly goes from 0 to 1, the other pulses the **Spring Trigger** parameter.

### 06 - Erroring Tox

`BP_UESample_Mixed_06_ErroringTox` loads a `.tox` that contains errors on purpose, to show how TouchEngine reports them in Unreal. The Blueprint prints a message from **On Tox Loaded** and the frame number from **On End Frame**, so you can see whether the `.tox` keeps running. Check the Message Log (category **TouchEngine**) while it runs.

## Niagara

> 💡 In each Niagara System, click the module items: the ones that matter, or that are tweaked, are commented on the side. The second sample isn't commented, because it's mostly the same as the first one, with more processing and effects on the particle positions.

### 01

`BP_UESample_Niagara_01` uses a 32-bit float TOP generated in TouchEngine. By default, the `.tox` loads a `.ply` file and rotates it continuously; each pixel of the TOP is a position. Niagara, Unreal's particle system, samples these positions and uses them as the base position of each particle. The result is close to a 1:1 view of the `.ply` file, as you'd see it as points in TouchDesigner.

### 02

`BP_UESample_Niagara_02` uses the same approach, but the positions come from a Noise TOP instead of a `.ply` file, sent to Unreal as a 32-bit float texture. Niagara samples the pixels for both the positions and the colors of the particles. The particle system is tweaked, so the final positions don't match the sampled texture 1:1.

## Other

### Sync

`BP_UESample_Other_Sync` shows how to keep inputs and outputs in step with **Synchronized** cook mode, and how to read the frame data of **On Start Frame** and **On End Frame**: frame IDs, **Frame Last Updated**, cook start and end times, and **Was Frame Dropped**.

Read the comments in its Blueprint. They explain why a cook can succeed without new outputs, for example when TouchEngine runs at a lower frame rate than Unreal. See also the [plugin's sync modes page](https://github.com/TouchDesigner/TouchEngine-UE/blob/UE5.9-Release/docs/sync-modes.md).

## Files without a placed sample

These files are in the project but have no sample placed in the level, or no Blueprint:

| File | Notes |
|---|---|
| `BP_UESample_TOP_02_SimpleTexture_RGBOut` | A Blueprint that isn't placed in the level. |
| `UESample_Mixed_03_SimpleBlendCubeTextureWFit.tox` | A `.tox` with no matching Blueprint. |
| `UESample_Niagara_03_Spout.tox`, `SpoutToNiagaraPlayground.toe` | A Spout to Niagara experiment, with no Blueprint. |
| `UESample_Other_nDisplay.tox` | A `.tox` for nDisplay setups, with no Blueprint. |
