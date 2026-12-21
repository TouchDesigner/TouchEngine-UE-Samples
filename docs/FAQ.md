# FAQ

This page covers the sample project. For questions about the plugin itself, see the [plugin FAQ](https://github.com/TouchDesigner/TouchEngine-UE/blob/UE5.9-Release/docs/FAQ.md).

> 💡 When something goes wrong, check the **Message Log** first (**Window > Developer Tools > Message Log**, category **TouchEngine**). It usually opens by itself when an error occurs. The **Output Log** has more detail.

## Opening and building

### The Unreal options are missing from the context menu when I right-click the `.uproject` file

This happens when the file association is broken. The Epic Games Launcher may show a "Fix the project files" message: click **Fix now**.

If it doesn't, right-click the `.uproject` file, select **Open with...**, and pick `UnrealVersionSelector.exe` from the Epic Games Launcher install folder (by default `C:\Program Files (x86)\Epic Games\Launcher\Engine\Binaries\Win64`).

### The project doesn't build

The samples project contains C++ code, so it needs the same tools as any C++ Unreal project. Unreal usually says which tool or version is missing. The most common one is Visual Studio: use Visual Studio 2026 (recommended), or Visual Studio 2022 17.14 or newer, with the "Game development with C++" workload. Download it from https://visualstudio.microsoft.com/downloads/.

If Unreal only says that the build failed, build from Visual Studio to see the errors (see [Option B](getting-started.md#option-b-build-from-visual-studio)).

### `Plugins/TouchEngine` is empty

You downloaded a ZIP from GitHub, or cloned without `--recurse-submodules`. Either run this in the repository folder:

```
git submodule update --init --recursive
```

or install a release of the plugin (see [Option C](getting-started.md#option-c-use-a-release-of-the-plugin)).

### I pulled the latest changes and now the project starts with errors

The plugin binaries you have are probably older than what the samples expect. Run:

```
git submodule update --init --recursive
```

Then rebuild:

- If you let Unreal build the plugin, delete `Plugins\TouchEngine\Binaries\Win64` and `Plugins\TouchEngine\Intermediate`, then open the project. Unreal rebuilds the plugin.
- If you build from Visual Studio, rebuild the solution.
- If you use a release of the plugin, download the latest one.

### I get an error about the map or lighting when the project opens

Rebuild the lighting: **Build > Build Lighting Only**.

## Running the samples

### The samples seem to load forever

Loading takes a few seconds: TouchEngine starts a separate process, then loads the `.tox`. Expect around 5 to 10 seconds, depending on your hardware. If it never finishes, check the Message Log and the plugin's [Loading .tox files](https://github.com/TouchDesigner/TouchEngine-UE/blob/UE5.9-Release/docs/FAQ.md#loading-tox-files) questions.

### I see several TouchEngine.exe processes in the Task Manager

That's expected. Each TouchEngine component runs its own TouchEngine process, and the editor also starts some to read a `.tox` and show its parameters, even when you aren't playing.

If Unreal crashes, some TouchEngine processes can be left running. End them from the Task Manager.

## Packaging

### My packaged project has no `.tox` files

The `.tox` files aren't Unreal assets, so they must be listed in **Project Settings > Packaging > Additional Non-Asset Directories to Copy**. The sample project already lists `TouchEngineSample/ToxAssets`. If you copy samples into your own project, add your `.tox` folder there too.

![Additional Non-Asset Directories To Copy](assets/additional_non_assets_dir.png?raw=true "Additional Non-Asset Directories To Copy")

### Packaging the samples takes a long time

Uncheck the shader formats the samples don't use. See [Package the project](getting-started.md#package-the-project).
