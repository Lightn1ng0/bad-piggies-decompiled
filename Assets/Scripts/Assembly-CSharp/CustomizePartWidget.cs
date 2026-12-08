using System;
using System.Collections.Generic;
using UnityEngine;

public class CustomizePartWidget : Widget
{
	[HideInInspector]
	public Button closeButton;

	private PartListing partListing;

	private ConstructionUI constructionUI;

	public CustomizePartUI customizeMenu;

	private BasePart.PartType centerPart;

	private List<BasePart.PartType> scope;

	private Action<BasePart.PartType> onPartListClose;

	private void Start()
	{
		constructionUI = UnityEngine.Object.FindAnyObjectByType<ConstructionUI>();
		EventManager.Connect<PartSelectedEvent>(OnPartSelected);
		CreatePartListing();
		if (constructionUI != null)
		{
			ConstructionUI obj = constructionUI;
			obj.OnPartsUnlocked = (Action)Delegate.Combine(obj.OnPartsUnlocked, new Action(OnPartsUnlocked));
		}
	}

	private void OnDestroy()
	{
		if (constructionUI != null)
		{
			ConstructionUI obj = constructionUI;
			obj.OnPartsUnlocked = (Action)Delegate.Remove(obj.OnPartsUnlocked, new Action(OnPartsUnlocked));
		}
		EventManager.Disconnect<PartSelectedEvent>(OnPartSelected);
	}

	private void OnPartsUnlocked()
	{
		CreatePartScope(UnityEngine.Object.FindAnyObjectByType<LevelManager>());
		partListing.SetPartScope(scope);
	}

	private void OnPartSelected(PartSelectedEvent evnt)
	{
		// centerPart = evnt.type;
	}

	public void OpenCustomizationForPart(BasePart part, Action<BasePart.PartType> onClose = null)
	{
		onPartListClose = onClose;
		if ((bool)part)
		{
			// centerPart = part.m_partType;
		}
		OpenPartList();
	}

	public void ClosePastList()
	{
		onPartListClose = null;
		if (closeButton != null)
		{
			closeButton.Activate();
		}
	}

	public void OpenPartList()
	{
		if (constructionUI != null)
		{
			constructionUI.SetEnabled(false, false);
		}
		if (partListing == null)
		{
			CreatePartListing();
		}
		LevelManager levelManager = UnityEngine.Object.FindAnyObjectByType<LevelManager>();
		LevelManager.GameState previousState = LevelManager.GameState.Building;
		if (levelManager != null)
		{
			previousState = levelManager.gameState;
			levelManager.SetGameState(LevelManager.GameState.CustomizingPart);
		}
		partListing.CenterOnPart(centerPart);
		partListing.Open(delegate
		{
			if (constructionUI != null)
			{
				constructionUI.SetEnabled(true, true);
				levelManager.SetGameState(previousState);
			}
		}, this);
		if (customizeMenu == null)
		{
			customizeMenu = gameObject.AddComponent<CustomizePartUI>();
		}
		customizeMenu.customPartWidget = this;
		customizeMenu.InitButtons(partListing, onPartListClose);
		// centerPart = BasePart.PartType.Unknown;
	}

	private void CreatePartListing()
	{
		if (!(partListing != null))
		{
			partListing = PartListing.Create();
			partListing.transform.parent = transform.parent.parent;
			partListing.Close();
			if (scope == null)
			{
				CreatePartScope(UnityEngine.Object.FindAnyObjectByType<LevelManager>());
			}
			partListing.SetPartScope(scope);
		}
	}

	private void CreatePartScope(LevelManager levelManager)
	{
		if (levelManager == null)
		{
			return;
		}
		scope = new List<BasePart.PartType>();
		for (int i = 0; i < levelManager.ConstructionUI.PartDescriptors.Count; i++)
		{
			scope.Add(levelManager.ConstructionUI.PartDescriptors[i].part.m_partType);
		}
		for (int j = 0; j < levelManager.ConstructionUI.UnlockedParts.Count; j++)
		{
			if (!scope.Contains(levelManager.ConstructionUI.UnlockedParts[j].part.m_partType))
			{
				scope.Add(levelManager.ConstructionUI.UnlockedParts[j].part.m_partType);
			}
		}
	}

	private bool IsRaceLevelUnlocked(BasePart.PartType type)
	{
		int num = GameProgress.GetAllStars() + GameProgress.GetRaceLevelUnlockedStars();
		string currentLevelIdentifier = Singleton<GameManager>.Instance.CurrentLevelIdentifier;
		RaceLevels.LevelUnlockablePartsData levelUnlockableData = WPFMonoBehaviour.gameData.m_raceLevels.GetLevelUnlockableData(currentLevelIdentifier);
		foreach (RaceLevels.UnlockableTier tier in levelUnlockableData.m_tiers)
		{
			if (tier.m_part == type)
			{
				return num >= tier.m_starLimit;
			}
		}
		return true;
	}

	private bool NewPartsInScope()
	{
		return false;
	}
}
