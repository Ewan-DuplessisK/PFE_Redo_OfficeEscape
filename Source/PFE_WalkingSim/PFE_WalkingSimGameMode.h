// Copyright Epic Games, Inc. All Rights Reserved.

#pragma once

#include "CoreMinimal.h"
#include "GameFramework/GameModeBase.h"
#include "PFE_WalkingSimGameMode.generated.h"

/**
 *  Simple GameMode for a third person game
 */
UCLASS(abstract)
class APFE_WalkingSimGameMode : public AGameModeBase
{
	GENERATED_BODY()

public:
	
	/** Constructor */
	APFE_WalkingSimGameMode();
};



