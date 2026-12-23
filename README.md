# TouchEngine For UE Plugin Samples Repository

* **Current Unreal Engine version:** `5.9.x`
* **Current TouchEngine version:** `2025.33550+`
* **Current Plugin version:** `1.9.0`

This Unreal project is a gallery you can walk through, with 27 commented examples for the TouchEngine for UE plugin: custom parameters, CHOP, TOP and DAT inputs and outputs, sync modes, and Niagara. It ends with The Beam Foundry, a light show driven by a single `.tox`.

![The Beam Foundry](docs/assets/samples/show_beams.jpg)

> 💡 This repository covers the sample project. The plugin itself and its full documentation are in the [TouchEngine-UE repository](https://github.com/TouchDesigner/TouchEngine-UE/).

## Requirements

The same as the plugin: TouchDesigner installed with a paid license, Unreal Engine 5.9 on Windows, and DirectX 12. See the [plugin requirements](https://github.com/TouchDesigner/TouchEngine-UE/blob/UE5.9-Release/docs/install.md#requirements).

This is a C++ project, so you also need Visual Studio 2026 (recommended), or Visual Studio 2022 17.14 or newer, to build it.

## Quick start

1. Clone the repository with its submodule, which contains the plugin:

   ```
   git clone --branch UE5.9-Release --recurse-submodules https://github.com/TouchDesigner/TouchEngine-UE-Samples.git
   ```

2. Open `TouchEngineUESamp.uproject` and accept when Unreal offers to rebuild the missing modules.
3. The gallery opens automatically. Press Play, walk up to a bench and press its **Start** button with **E** or a click. Hold **Shift** to sprint.

The [Getting Started](docs/getting-started.md) page covers the other ways to build or install the plugin, and updating.

## Documentation

* [Getting Started](docs/getting-started.md): clone, build and update the project.
* [Samples Documentation](docs/samples.md): how to use the gallery, what each bench shows, and where to find its `.tox` and Blueprint.
* [The .tox files](docs/tox-files.md): the inputs, parameters and outputs of each `.tox`, and how the networks are built.
* [FAQ](docs/FAQ.md)

For the plugin itself (installation, features, sync modes, packaging), see the [plugin documentation](https://github.com/TouchDesigner/TouchEngine-UE/).

## Using a specific build of TouchEngine

See [Choose which TouchDesigner build TouchEngine uses](https://github.com/TouchDesigner/TouchEngine-UE/blob/UE5.9-Release/docs/install.md#choose-which-touchdesigner-build-touchengine-uses) in the plugin documentation.

## Known issues and current limitations

See the [plugin's known issues](https://github.com/TouchDesigner/TouchEngine-UE/blob/UE5.9-Release/docs/FAQ.md#known-issues) and the release notes on the [Releases page](https://github.com/TouchDesigner/TouchEngine-UE/releases).
