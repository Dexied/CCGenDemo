/**
 * Copyright (C) 2027 | Created by dexied | Sultan Sultanov | Dexied Games
 * All rights reserved!
 * Discord: https://discord.gg/mqV52Qf
 */

using UnrealBuildTool;

public class CCGenDemoTarget : TargetRules
{
    public CCGenDemoTarget(TargetInfo Target) : base(Target)
    {
        Type = TargetType.Game;
        DefaultBuildSettings = BuildSettingsVersion.Latest;
        IncludeOrderVersion = EngineIncludeOrderVersion.Unreal5_9;
        ExtraModuleNames.Add("CCGenDemo");
    }
}
