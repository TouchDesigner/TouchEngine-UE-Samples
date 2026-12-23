# Getting started

## Clone the repository

The TouchEngine plugin is included as a Git submodule in `Plugins/TouchEngine`. Clone with `--recurse-submodules` so that it is downloaded too:

```
git clone --branch UE5.9-Release --recurse-submodules https://github.com/TouchDesigner/TouchEngine-UE-Samples.git
```

- Replace `UE5.9-Release` with another branch if you need a different engine version.
- You can use the SSH URL of the repository instead.

> 💡 A ZIP downloaded from GitHub's **Code** button doesn't include the submodule: `Plugins/TouchEngine` is empty. In that case, [use a release of the plugin](#option-c-use-a-release-of-the-plugin).

## Build the project and the plugin

The repository doesn't contain compiled binaries. Choose one of these options.

### Option A: let Unreal build it

Requires Visual Studio 2026 (recommended), or Visual Studio 2022 17.14 or newer, with the "Game development with C++" workload.

1. Double-click `TouchEngineUESamp.uproject`.
2. Unreal reports that modules are missing or were built with a different engine version, and offers to rebuild them. Click **Yes**.
3. The first build takes a few minutes. The editor opens when it's done.

### Option B: build from Visual Studio

Use this if you want to debug, or if Option A fails and you want to see the build errors.

1. Right-click `TouchEngineUESamp.uproject` and select **Generate Visual Studio project files**.

   ![Generate Visual Studio project files](assets/ueSamples01.png?raw=true "Generate Visual Studio project files")

2. Open the generated `TouchEngineUESamp.sln` in Visual Studio 2026 (recommended), or Visual Studio 2022 17.14 or newer.
3. In the Solution Explorer, right-click the `TouchEngineUESamp` project and select **Set as Startup Project**. It appears in bold.

   ![Set as Startup Project](assets/ueSamples_startup.png?raw=true "Set as Startup Project")

4. In the toolbar, set the configuration to `Development Editor` and the platform to `Win64`.

   ![Configuration and platform](assets/ueSamples_configuration.png?raw=true "Configuration and platform")

5. Right-click the solution and select **Rebuild Solution**. It can take a few minutes.

   ![Rebuild Solution](assets/ueSamples02.png?raw=true "Rebuild Solution")

6. Open `TouchEngineUESamp.uproject` in Unreal Engine 5.9, or start it from Visual Studio.

### Option C: use a release of the plugin

The project has a small C++ module of its own, so Unreal builds that part on first launch (see Option A), but the plugin itself comes prebuilt.

1. Download the latest `TouchEngine-UE_<version>.zip` for your engine version from the [plugin's Releases page](https://github.com/TouchDesigner/TouchEngine-UE/releases).
2. Delete the contents of `Plugins/TouchEngine`, then unzip the archive into `Plugins`. The result must look like this:

   ```
   Plugins/
     TouchEngine/
       Binaries/
       Config/
       Intermediate/
       Resources/
       Source/
       TouchEngine.uplugin
   ```

3. Open `TouchEngineUESamp.uproject` in Unreal Engine 5.9.

## Open the gallery

The project opens on `Content/TouchEngineSamples/Maps/L_TouchEngineSamples`. The first time, Unreal compiles shaders for a few minutes. Press Play, walk to a bench and press **Start**. The [samples page](samples.md) explains the controls and each bench.

## Update

```
git pull
git submodule update --init --recursive
```

The second command moves the plugin to the version the samples expect. If you built the plugin yourself, rebuild after updating (Option A or B). If you get errors at startup, see the [FAQ](FAQ.md).

## Package the project

Before packaging, follow the plugin's [packaging checklist](https://github.com/TouchDesigner/TouchEngine-UE/blob/UE5.9-Release/docs/packaging.md). This project already lists its `.tox` folder, which also holds the movie clips, in **Additional Non-Asset Directories to Copy**. Unreal copies everything in that folder, so keep your TouchDesigner projects (`.toe`) somewhere else. Here they are in the `TouchDesigner` folder.

The project only compiles shaders for DirectX 12 (SM5), which keeps packaging short. TouchEngine needs DirectX 12, so leave `D3D11 Targeted Shader Formats` and `Vulkan Targeted Shader Formats` unchecked in **Project Settings > Platforms > Windows**. If you copy samples into your own project, uncheck them there too.

Nanite and virtual shadow maps need SM6, so they are off here. The gallery is made of simple shapes and doesn't need them. If your own project uses them, check SM6 under **D3D12 Targeted Shader Formats**.
