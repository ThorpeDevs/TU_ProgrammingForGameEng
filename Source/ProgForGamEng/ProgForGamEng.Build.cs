// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class ProgForGamEng : ModuleRules
{
	public ProgForGamEng(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"ProgForGamEng",
			"ProgForGamEng/Variant_Platforming",
			"ProgForGamEng/Variant_Platforming/Animation",
			"ProgForGamEng/Variant_Combat",
			"ProgForGamEng/Variant_Combat/AI",
			"ProgForGamEng/Variant_Combat/Animation",
			"ProgForGamEng/Variant_Combat/Gameplay",
			"ProgForGamEng/Variant_Combat/Interfaces",
			"ProgForGamEng/Variant_Combat/UI",
			"ProgForGamEng/Variant_SideScrolling",
			"ProgForGamEng/Variant_SideScrolling/AI",
			"ProgForGamEng/Variant_SideScrolling/Gameplay",
			"ProgForGamEng/Variant_SideScrolling/Interfaces",
			"ProgForGamEng/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
