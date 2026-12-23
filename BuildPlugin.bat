@echo off
rem Builds a package of the TouchEngine plugin that you can copy into another project.
rem Usage: BuildPlugin.bat "<UE folder>" "<output folder>"
rem Example: BuildPlugin.bat "C:\Program Files\Epic Games\UE_5.9" "C:\Temp\TouchEnginePackage"
rem The output folder must be outside this project.

if "%~2"=="" (
    echo Usage: BuildPlugin.bat "<UE folder>" "<output folder>"
    exit /b 1
)

call "%~1\Engine\Build\BatchFiles\RunUAT.bat" BuildPlugin -Plugin="%~dp0Plugins\TouchEngine\TouchEngine.uplugin" -Package="%~2\TouchEngine" -TargetPlatforms=Win64 -Rocket
