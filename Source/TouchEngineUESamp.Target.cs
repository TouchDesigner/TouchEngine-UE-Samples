// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;
using System.Collections.Generic;

public class TouchEngineUESampTarget : TargetRules
{
	public TouchEngineUESampTarget(TargetInfo Target) : base(Target)
	{
		Type = TargetType.Game;
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		ExtraModuleNames.Add("TouchEngineUESamp");
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest; // Same as the editor target, so packaged builds compile with the same include order
	}
}
