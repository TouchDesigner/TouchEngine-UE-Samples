// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;
using System.Collections.Generic;

public class TouchEngineUESampEditorTarget : TargetRules
{
	public TouchEngineUESampEditorTarget(TargetInfo Target) : base(Target)
	{
		Type = TargetType.Editor;
		DefaultBuildSettings = BuildSettingsVersion.Latest;
        ExtraModuleNames.Add("TouchEngineUESamp");

        // ~ IncludeOrderVersion ~
        // This flag was introduced by Epic for providing backward compatibility to a change in the way they process include orders
        // Setting IncludeOrderVersion to EngineIncludeOrderVersion.Latest always uses Epic's latest include order, which is what a new project uses
        IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
    }
}
