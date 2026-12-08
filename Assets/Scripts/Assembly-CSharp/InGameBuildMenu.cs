using UnityEngine;

public class InGameBuildMenu : WPFMonoBehaviour
{
	public struct AutoBuildEvent : EventManager.Event
	{
		public int availableBlueprints;

		public bool usedState;

		public AutoBuildEvent(int availableBlueprints, bool usedState)
		{
			this.availableBlueprints = availableBlueprints;
			this.usedState = usedState;
		}
	}

	public struct ApplySuperGlueEvent : EventManager.Event
	{
		public int availableSuperGlue;

		public bool usedState;

		public ApplySuperGlueEvent(int availableSuperGlue, bool usedState)
		{
			this.availableSuperGlue = availableSuperGlue;
			this.usedState = usedState;
		}
	}

	public struct ApplySuperMagnetEvent : EventManager.Event
	{
		public int availableSuperMagnet;

		public bool usedState;

		public ApplySuperMagnetEvent(int availableSuperMagnet, bool usedState)
		{
			this.availableSuperMagnet = availableSuperMagnet;
			this.usedState = usedState;
		}
	}

	public struct ApplyTurboChargeEvent : EventManager.Event
	{
		public int availableTurboCharge;

		public bool usedState;

		public ApplyTurboChargeEvent(int availableTurboCharge, bool usedState)
		{
			this.availableTurboCharge = availableTurboCharge;
			this.usedState = usedState;
		}
	}

	public struct ApplyNightVisionEvent : EventManager.Event
	{
		public int availableNightVision;

		public bool usedState;

		public ApplyNightVisionEvent(int availableNightVision, bool usedState)
		{
			this.availableNightVision = availableNightVision;
			this.usedState = usedState;
		}
	}

	[SerializeField]
	private PartSelector partSelector;

	[SerializeField]
	private PowerupButton superGlueButton;

	[SerializeField]
	private PowerupButton superMagnetButton;

	[SerializeField]
	private PowerupButton turboChargeButton;

	[SerializeField]
	private PowerupButton superBluePrintButton;

	[SerializeField]
	private PowerupButton nightVisionButton;

	[SerializeField]
	private ToolboxButton toolboxButton;

	[SerializeField]
	private PigMechanic pigMechanic;

	[SerializeField]
	private GameObject tutorialButton;

	[SerializeField]
	private GameObject autoBuildButton;

	[SerializeField]
	private GameObject superBuildSelection;

	[SerializeField]
	private GameObject playButton;

	[SerializeField]
	private GameObject editorButtons;

	[SerializeField]
	private TextMesh[] trackLabel;

	public GameObject SuperBuildSelection
	{
		get
		{
			return superBuildSelection;
		}
	}

	public GameObject AutoBuildButton
	{
		get
		{
			return autoBuildButton;
		}
	}

	public GameObject TutorialButton
	{
		get
		{
			return tutorialButton;
		}
	}

	public GameObject PlayButton
	{
		get
		{
			return playButton;
		}
	}

	public PowerupButton NightVisionButton
	{
		get
		{
			return nightVisionButton;
		}
	}

	public PowerupButton SuperBluePrintButton
	{
		get
		{
			return superBluePrintButton;
		}
	}

	public PowerupButton TurboChargeButton
	{
		get
		{
			return turboChargeButton;
		}
	}

	public PowerupButton SuperMagnetButton
	{
		get
		{
			return superMagnetButton;
		}
	}

	public PowerupButton SuperGlueButton
	{
		get
		{
			return superGlueButton;
		}
	}

	public ToolboxButton ToolboxButton
	{
		get
		{
			return toolboxButton;
		}
	}

	public PartSelector PartSelector
	{
		get
		{
			return partSelector;
		}
	}

	public PigMechanic PigMechanic
	{
		get
		{
			return pigMechanic;
		}
	}

	private void Awake()
	{
		EventManager.Connect<PartPlacedEvent>(OnPartPlaced);
		EventManager.Connect<PartRemovedEvent>(OnPartRemoved);
	}

	private void OnDestroy()
	{
		EventManager.Disconnect<PartPlacedEvent>(OnPartPlaced);
		EventManager.Disconnect<PartRemovedEvent>(OnPartRemoved);
	}

	private void OnPartRemoved(PartRemovedEvent data)
	{
		if (data.partType == BasePart.PartType.Egg && !WPFMonoBehaviour.levelManager.CurrentGameMode.ContraptionProto.HasPart(BasePart.PartType.Egg, BasePart.PartTier.Legendary) && WPFMonoBehaviour.levelManager.CurrentGameMode.ContraptionProto.HasAlienGlue)
		{
			WPFMonoBehaviour.levelManager.CurrentGameMode.ContraptionProto.RemoveSuperGlue();
		}
	}

	private void OnPartPlaced(PartPlacedEvent data)
	{
		if (data.partType == BasePart.PartType.Egg && data.partTier == BasePart.PartTier.Legendary && !WPFMonoBehaviour.levelManager.CurrentGameMode.ContraptionProto.HasSuperGlue)
		{
			WPFMonoBehaviour.levelManager.CurrentGameMode.ContraptionProto.ApplySuperGlue(Glue.Type.Alien);
		}
	}

	private void Start()
	{
		if ((bool)WPFMonoBehaviour.levelManager)
		{
			superGlueButton.SetAvailable(WPFMonoBehaviour.levelManager.SuperGlueAllowed);
			superMagnetButton.SetAvailable(WPFMonoBehaviour.levelManager.SuperMagnetAllowed);
			turboChargeButton.SetAvailable(WPFMonoBehaviour.levelManager.TurboChargeAllowed);
			superBluePrintButton.SetAvailable(WPFMonoBehaviour.levelManager.SuperBluePrintsAllowed);
			nightVisionButton.SetAvailable(WPFMonoBehaviour.levelManager.m_darkLevel);
		}
	}

	private void SetButtonAmountText(PowerupButton powerupButton, int amount)
	{
		string text = amount != 0 ? amount.ToString() : string.Empty;
		powerupButton.SetText(text);
	}

	private Transform FindRecursively(Transform root, string name)
	{
		Transform transform = root.Find(name);
		if ((bool)transform)
		{
			return transform;
		}
		int childCount = root.childCount;
		for (int i = 0; i < childCount; i++)
		{
			transform = FindRecursively(root.GetChild(i), name);
			if ((bool)transform)
			{
				return transform;
			}
		}
		return null;
	}

	private void OnEnable()
	{
		if (WPFMonoBehaviour.levelManager.CurrentGameMode.ContraptionProto.HasPart(BasePart.PartType.Egg, BasePart.PartTier.Legendary))
		{
			WPFMonoBehaviour.levelManager.CurrentGameMode.ContraptionProto.ApplySuperGlue(Glue.Type.Alien);
		}
		SetButtonAmountText(superBluePrintButton, GameProgress.BluePrintCount());
		SetButtonAmountText(superGlueButton, GameProgress.SuperGlueCount());
		SetButtonAmountText(superMagnetButton, GameProgress.SuperMagnetCount());
		SetButtonAmountText(turboChargeButton, GameProgress.TurboChargeCount());
		SetButtonAmountText(nightVisionButton, GameProgress.NightVisionCount());
		if ((bool)WPFMonoBehaviour.levelManager && (bool)WPFMonoBehaviour.levelManager.ContraptionProto)
		{
			superGlueButton.SetUsedState(WPFMonoBehaviour.levelManager.ContraptionProto.HasRegularGlue);
			superMagnetButton.SetUsedState(WPFMonoBehaviour.levelManager.ContraptionProto.HasSuperMagnet);
			turboChargeButton.SetUsedState(WPFMonoBehaviour.levelManager.ContraptionProto.HasTurboCharge);
			nightVisionButton.SetUsedState(WPFMonoBehaviour.levelManager.ContraptionProto.HasNightVision);
		}
		else
		{
			superGlueButton.SetUsedState(false);
			superMagnetButton.SetUsedState(false);
			turboChargeButton.SetUsedState(false);
			nightVisionButton.SetUsedState(false);
		}
		bool flag = GameProgress.GetBool(Singleton<GameManager>.Instance.CurrentSceneName + "_autobuild_available");
		superBluePrintButton.SetUsedState(flag);
		SetSuperAutoBuildAvailable(flag);
		EventManager.Connect<AutoBuildEvent>(SetSuperAutoBuildButtonAmount);
		EventManager.Connect<ApplySuperGlueEvent>(SetSuperGlueButtonAmount);
		EventManager.Connect<ApplySuperMagnetEvent>(SetSuperMagnetButtonAmount);
		EventManager.Connect<ApplyTurboChargeEvent>(SetTurboChargeButtonAmount);
		EventManager.Connect<ApplyNightVisionEvent>(SetNightVisionButtonAmount);
		if ((bool)editorButtons)
		{
			editorButtons.SetActive(false);
		}
	}

	private void OnDisable()
	{
		EventManager.Disconnect<AutoBuildEvent>(SetSuperAutoBuildButtonAmount);
		EventManager.Disconnect<ApplySuperGlueEvent>(SetSuperGlueButtonAmount);
		EventManager.Disconnect<ApplySuperMagnetEvent>(SetSuperMagnetButtonAmount);
		EventManager.Disconnect<ApplyTurboChargeEvent>(SetTurboChargeButtonAmount);
		EventManager.Disconnect<ApplyNightVisionEvent>(SetNightVisionButtonAmount);
	}

	public void SetSuperAutoBuildAvailable(bool available)
	{
		if (available)
		{
			autoBuildButton.gameObject.SetActive(false);
			superBuildSelection.gameObject.SetActive(true);
		}
	}

	public void RefreshPowerUpCounts()
	{
		SetSuperAutoBuildButtonAmount(new AutoBuildEvent(GameProgress.BluePrintCount(), false));
		SetSuperGlueButtonAmount(new ApplySuperGlueEvent(GameProgress.SuperGlueCount(), false));
		SetSuperMagnetButtonAmount(new ApplySuperMagnetEvent(GameProgress.SuperMagnetCount(), false));
		SetTurboChargeButtonAmount(new ApplyTurboChargeEvent(GameProgress.TurboChargeCount(), false));
		SetNightVisionButtonAmount(new ApplyNightVisionEvent(GameProgress.NightVisionCount(), false));
	}

	private void SetSuperAutoBuildButtonAmount(AutoBuildEvent eventData)
	{
		SetButtonAmountText(superBluePrintButton, eventData.availableBlueprints);
		superBluePrintButton.SetUsedState(eventData.usedState);
	}

	private void SetSuperGlueButtonAmount(ApplySuperGlueEvent eventData)
	{
		SetButtonAmountText(superGlueButton, eventData.availableSuperGlue);
		superGlueButton.SetUsedState(eventData.usedState);
	}

	private void SetSuperMagnetButtonAmount(ApplySuperMagnetEvent eventData)
	{
		SetButtonAmountText(superMagnetButton, eventData.availableSuperMagnet);
		superMagnetButton.SetUsedState(eventData.usedState);
	}

	private void SetTurboChargeButtonAmount(ApplyTurboChargeEvent eventData)
	{
		SetButtonAmountText(turboChargeButton, eventData.availableTurboCharge);
		turboChargeButton.SetUsedState(eventData.usedState);
	}

	private void SetNightVisionButtonAmount(ApplyNightVisionEvent eventData)
	{
		SetButtonAmountText(nightVisionButton, eventData.availableNightVision);
		nightVisionButton.SetUsedState(eventData.usedState);
	}

	private void SetTrackIndex()
	{
	}

	public void NextTrack()
	{
	}

	public void PreviousTrack()
	{
	}
}
