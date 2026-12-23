/**
 * Copyright (C) 2027 | Created by dexied | Sultan Sultanov | Dexied Games
 * All rights reserved!
 * Discord: https://discord.gg/mqV52Qf
 */

using UnrealBuildTool;

public class CCGenDemo : ModuleRules
{
    public CCGenDemo(ReadOnlyTargetRules Target) : base(Target)
    {
        PrivateDependencyModuleNames.AddRange(new[] { "Core", "CoreUObject", "Engine" });
    }
}
