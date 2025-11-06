// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class PFE_WalkingSim : ModuleRules
{
	public PFE_WalkingSim(ReadOnlyTargetRules Target) : base(Target)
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
			"PFE_WalkingSim",
			"PFE_WalkingSim/Variant_Platforming",
			"PFE_WalkingSim/Variant_Platforming/Animation",
			"PFE_WalkingSim/Variant_Combat",
			"PFE_WalkingSim/Variant_Combat/AI",
			"PFE_WalkingSim/Variant_Combat/Animation",
			"PFE_WalkingSim/Variant_Combat/Gameplay",
			"PFE_WalkingSim/Variant_Combat/Interfaces",
			"PFE_WalkingSim/Variant_Combat/UI",
			"PFE_WalkingSim/Variant_SideScrolling",
			"PFE_WalkingSim/Variant_SideScrolling/AI",
			"PFE_WalkingSim/Variant_SideScrolling/Gameplay",
			"PFE_WalkingSim/Variant_SideScrolling/Interfaces",
			"PFE_WalkingSim/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
