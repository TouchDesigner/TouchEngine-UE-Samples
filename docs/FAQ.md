# FAQ

This page covers the sample project. For questions about the plugin itself, see the [plugin FAQ](https://github.com/TouchDesigner/TouchEngine-UE/blob/UE5.9-Release/docs/FAQ.md).

> 💡 When something goes wrong, check the **Message Log** first (**Window > Developer Tools > Message Log**, category **TouchEngine**). It usually opens by itself when an error occurs. The **Output Log** has more detail.

## Opening and building

### The Unreal options are missing from the context menu when I right-click the `.uproject` file

This happens when the file association is broken. The Epic Games Launcher may show a "Fix the project files" message: click **Fix now**.

If it doesn't, right-click the `.uproject` file, select **Open with...**, and pick `UnrealVersionSelector.exe` from the Epic Games Launcher install folder (by default `C:\Program Files (x86)\Epic Games\Launcher\Engine\Binaries\Win64`).

### The project doesn't build

The samples project has a C++ module, so it needs the same tools as any C++ Unreal project. Unreal usually says which tool or version is missing. The most common one is Visual Studio: use Visual Studio 2026 (recommended), or Visual Studio 2022 17.14 or newer, with the "Game development with C++" workload. Download it from https://visualstudio.microsoft.com/downloads/.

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

### I had my own changes in the old sample level

The gallery replaces the first-person level, its character, and the buttons you had to shoot. They are still in the repository's history, for example in the UE5.7 branch. Almost all `.tox` files and sample Blueprints kept their file names, but most of their inputs, outputs and parameters are new.

## Running the samples

### Nothing happens on a bench

The `.tox` files load on demand. Look at the bench's **Start** button and press **E** or click. The light next to it turns green when the `.tox` is live.

### The samples seem to load forever

Loading takes a few seconds: TouchEngine starts a separate process, then loads the `.tox`. Expect around 5 to 10 seconds, depending on your hardware. If it never finishes, check the Message Log and the plugin's [Loading .tox files](https://github.com/TouchDesigner/TouchEngine-UE/blob/UE5.9-Release/docs/FAQ.md#loading-tox-files) questions.

### The frame rate drops when I click outside Unreal

Unreal slows down while another window is active. Turn off **Editor Preferences > General > Performance > Use Less CPU when in Background**.

### Bench 24 shows no banana

The scan comes from the samples folder of the TouchDesigner installation. Check that it was installed with TouchDesigner.

### The log says a cook timed out when a sample starts

It does no harm if it happens once, right after the `.tox` has loaded: the first cook takes the longest. Since version 1.9.1, the plugin gives that cook more time (**First Cook Timeout**, 5 seconds). If you see the message on every sample, update the plugin.

If it repeats while a sample runs, raise **Cook Timeout** in the TouchEngine component.

### I see several TouchEngine.exe processes in the Task Manager

That's expected. Each TouchEngine component runs its own TouchEngine process, and the editor also starts some to read a `.tox` and show its parameters, even when you aren't playing.

If Unreal crashes, some TouchEngine processes can be left running. End them from the Task Manager.

## Packaging

### My packaged project has no `.tox` files

The `.tox` files aren't Unreal assets, so they must be listed in **Project Settings > Packaging > Additional Non-Asset Directories to Copy**. The sample project already lists `TouchEngineSample/ToxAssets`. If you copy samples into your own project, add your `.tox` folder there too. The screenshot shows another project, with a folder named `TDToxFiles`.

![Additional Non-Asset Directories To Copy](assets/additional_non_assets_dir.png?raw=true "Additional Non-Asset Directories To Copy")

### Packaging the samples takes a long time

Most of the time goes into compiling shaders, and the next build is faster. The project already leaves out the shader formats it doesn't need. In your own project, uncheck them too: see [Package the project](getting-started.md#package-the-project).
