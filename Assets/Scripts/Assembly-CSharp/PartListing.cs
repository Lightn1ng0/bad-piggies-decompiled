using System;
using System.Collections.Generic;
using UnityEngine;

public class PartListing : Widget
{
	private class PartData
	{
		private static PartListing partList;

		public Dictionary<BasePart.PartTier, List<BasePart>> parts;

		public Dictionary<BasePart.PartTier, List<GameObject>> partInstances;

		private Transform selectedIcon;

		private BasePart.PartType type;

		public BasePart.PartType PartType
		{
			get
			{
				return type;
			}
		}

		public Transform SelectedIcon
		{
			get
			{
				return selectedIcon;
			}
		}

		public PartData(BasePart part, PartListing partListInstance)
		{
			partList = partListInstance;
			parts = new Dictionary<BasePart.PartTier, List<BasePart>>();
			parts.Add(part.m_partTier, new List<BasePart>());
			parts[part.m_partTier].Add(part);
			type = part.m_partType;
			CustomPartInfo customPart = WPFMonoBehaviour.gameData.GetCustomPart(part.m_partType);
			partInstances = new Dictionary<BasePart.PartTier, List<GameObject>>();
			partInstances.Add(part.m_partTier, new List<GameObject>());
			selectedIcon = null;
			if (customPart == null)
			{
				return;
			}
			for (int i = 0; i < customPart.PartList.Count; i++)
			{
				if (customPart.PartList[i].VisibleOnPartListBeforeUnlocking)
				{
					if (!parts.ContainsKey(customPart.PartList[i].m_partTier))
					{
						parts.Add(customPart.PartList[i].m_partTier, new List<BasePart>());
					}
					parts[customPart.PartList[i].m_partTier].Add(customPart.PartList[i]);
					if (!partInstances.ContainsKey(customPart.PartList[i].m_partTier))
					{
						partInstances.Add(customPart.PartList[i].m_partTier, new List<GameObject>());
					}
				}
			}
		}

		public int PartCount(BasePart.PartTier tier)
		{
			return parts.ContainsKey(tier) ? parts[tier].Count : 0;
		}

		public int RowWidth()
		{
			int num = 0;
			foreach (KeyValuePair<BasePart.PartTier, List<BasePart>> part in parts)
			{
				if (part.Value.Count > num)
				{
					num = part.Value.Count;
				}
			}
			if (parts.ContainsKey(BasePart.PartTier.Epic) && parts.ContainsKey(BasePart.PartTier.Legendary))
			{
				int num2 = parts[BasePart.PartTier.Epic].Count + parts[BasePart.PartTier.Legendary].Count;
				num = ((num2 <= num) ? num : num2);
			}
			return num;
		}

		public Sprite GetIcon(BasePart.PartTier tier, int index)
		{
			BasePart basePart = ((index >= PartCount(tier)) ? null : parts[tier][index]);
			return basePart.m_constructionIconSprite;
		}

		public void AddPartRoot(BasePart.PartTier partTier, GameObject partRoot)
		{
			if (partInstances.ContainsKey(partTier) && parts.ContainsKey(partTier))
			{
				partRoot.name = parts[partTier][partInstances[partTier].Count].name;
				partInstances[partTier].Add(partRoot);
			}
		}

		public void AddSelectedIcon(Transform icon)
		{
			selectedIcon = icon;
			int lastUsedPartIndex = CustomizationManager.GetLastUsedPartIndex(type);
			UpdateSelectionIcon(WPFMonoBehaviour.gameData.GetCustomPart(type, lastUsedPartIndex).name);
		}

		public void UpdateSelectionIcon(string partName)
		{
			if (partInstances == null)
			{
				return;
			}
			foreach (KeyValuePair<BasePart.PartTier, List<GameObject>> partInstance in partInstances)
			{
				int num = 0;
				foreach (GameObject item in partInstance.Value)
				{
					if (partName == item.name)
					{
						partList.ToDark(item, false);
						partList.ClearNewTags(item);
						if (partList.scrollbarNewTags.ContainsKey(item))
						{
							UnityEngine.Object.Destroy(partList.scrollbarNewTags[item]);
							partList.scrollbarNewTags.Remove(item);
						}
					}
					else if (item != null)
					{
						partList.ToDark(item, true);
					}
					num++;
				}
			}
		}

		public void PlaySelectionAudio(string partName)
		{
			if (parts == null)
			{
				return;
			}
			foreach (KeyValuePair<BasePart.PartTier, List<BasePart>> part in parts)
			{
				for (int i = 0; i < part.Value.Count; i++)
				{
					if (!(part.Value[i].name == partName))
					{
						continue;
					}
					for (int j = 0; j < part.Value[i].tags.Count; j++)
					{
						switch (part.Value[i].tags[j])
						{
						case "Xmas_pig":
							Singleton<AudioManager>.Instance.SpawnOneShotEffect(WPFMonoBehaviour.gameData.commonAudioCollection.jingleBell, WPFMonoBehaviour.mainCamera.transform.position);
							break;
						case "Alien_pig":
						{
							AudioSource[] alienLanguage = WPFMonoBehaviour.gameData.commonAudioCollection.alienLanguage;
							AudioSource effectSource = alienLanguage[UnityEngine.Random.Range(0, alienLanguage.Length)];
							Singleton<AudioManager>.Instance.SpawnOneShotEffect(effectSource, WPFMonoBehaviour.mainCamera.transform.position);
							break;
						}
						case "Alien_part":
							Singleton<AudioManager>.Instance.SpawnOneShotEffect(WPFMonoBehaviour.gameData.commonAudioCollection.alienBeepBoop, WPFMonoBehaviour.mainCamera.transform.position);
							break;
						}
					}
				}
			}
		}

		public bool ContainsNewParts()
		{
			foreach (KeyValuePair<BasePart.PartTier, List<BasePart>> part in parts)
			{
				for (int i = 0; i < part.Value.Count; i++)
				{
					if (CustomizationManager.IsPartNew(part.Value[i]))
					{
						return true;
					}
				}
			}
			return false;
		}

		public void ClearPartRoots()
		{
			foreach (KeyValuePair<BasePart.PartTier, List<GameObject>> partInstance in partInstances)
			{
				partInstance.Value.Clear();
			}
		}
	}

	public Action<float> OnPartListingMoved;

	public Action OnPartListDragBegin;

	[SerializeField]
	private float verticalPadding;

	[SerializeField]
	private float horizontalPadding;

	[SerializeField]
	private float partPadding;

	[SerializeField]
	private float firstRowPadding;

	[SerializeField]
	private GameObject regularIcon;

	[SerializeField]
	private GameObject commonIcon;

	[SerializeField]
	private GameObject rareIcon;

	[SerializeField]
	private GameObject epicIcon;

	[SerializeField]
	private GameObject legendaryIcon;

	[SerializeField]
	private GameObject emptyIcon;

	[SerializeField]
	private GameObject selectedIcon;

	[SerializeField]
	private PartListingScrollbar scrollbar;

	[SerializeField]
	private int momentumSlide;

	[SerializeField]
	private float limitMargin;

	[SerializeField]
	private float sideMargin;

	[SerializeField]
	private float iconScale;

	[SerializeField]
	private Color darken;

	[SerializeField]
	private Color darkenGray;

	[SerializeField]
	private Material grayMaterial;

	[SerializeField]
	private GameObject toggleButton;

	[SerializeField]
	private string sortingLayer;

	private static PartListing instance;

	private Dictionary<string, Material> darkMaterials;

	private Dictionary<string, Material> normalMaterials;

	private Vector2 lastInputPos;

	private float deltaX;

	private float totalWidth;

	private float targetPosition;

	private float lastMovement;

	private bool interacting;

	private bool targeting;

	private Transform scrollPivot;

	private List<float> columns;

	private float xVelocity;

	private bool isInit;

	private bool showAll = true;

	private Action onClose;

	private Dictionary<BasePart.PartType, PartData> parts;

	private Dictionary<GameObject, GameObject> scrollbarNewTags;

	private List<GameObject> newButtons;

	private List<BasePart.PartType> partOrder;

	private List<BasePart.PartType> customPartScope;

	private List<GameObject> emptyParts;

	private BasePart.PartType centerPart;

	private GameData gameData;

	private string[] cachedPartTypeNames;

	private string[] cachedPartTierNames;

	private bool cachedSecretWilfred;

	private int PartTypeCount
	{
		get
		{
			if (cachedPartTypeNames == null)
			{
				cachedPartTypeNames = Enum.GetNames(typeof(BasePart.PartType));
			}
			return cachedPartTypeNames.Length;
		}
	}

	private int PartTierCount
	{
		get
		{
			if (cachedPartTierNames == null)
			{
				cachedPartTierNames = Enum.GetNames(typeof(BasePart.PartTier));
			}
			return cachedPartTierNames.Length;
		}
	}

	private float MoveLimit
	{
		get
		{
			Camera cam = WPFMonoBehaviour.hudCamera;
			float halfWidth = cam.orthographicSize * cam.aspect;
			return halfWidth - sideMargin;
		}
	}

	private float RightLimit
	{
		get
		{
			return 0f - MoveLimit;
		}
	}

	private float LeftLimit
	{
		get
		{
			if (RightLimit < 0f - (totalWidth - MoveLimit))
			{
				return RightLimit;
			}
			return 0f - (totalWidth - MoveLimit);
		}
	}

	public float LastMovement
	{
		get
		{
			return lastMovement;
		}
	}

	private void Awake()
	{
		Init();
	}

	public void Init()
	{
		if (!isInit)
		{
			newButtons = new List<GameObject>();
			scrollbarNewTags = new Dictionary<GameObject, GameObject>();
			gameData = WPFMonoBehaviour.gameData;
			toggleButton.SetActive(false);
			emptyParts = new List<GameObject>();
			darkMaterials = new Dictionary<string, Material>();
			normalMaterials = new Dictionary<string, Material>();
			transform.position = WPFMonoBehaviour.hudCamera.transform.position + new Vector3(0f, 0f, 6f);
			columns = new List<float>();
			instance = this;
			FillPartData();
			ReadPartOrder();
			cachedSecretWilfred = GameProgress.GetBool("SecretWilfred");
			isInit = true;
		}
	}

	private void CheckSecretWilfred(CustomizePartWidget widget)
	{
		bool secretWilfred = GameProgress.GetBool("SecretWilfred");

		if (cachedSecretWilfred == secretWilfred)
		{
			return;
		}

		cachedSecretWilfred = secretWilfred;

		RefreshPartListing(widget);
	}

	private void RefreshPartListing(CustomizePartWidget widget)
	{
		ClearNewbuttons();
		ClearGUI();

		FillPartData();

		CreateGUI();
		CreateSelectionIcons();

		targetPosition = GetTargetPosition();

		if (widget.customizeMenu != null)
		{
			widget.customizeMenu.ResetButtonInitialization();			
		}
	}

	private void OnEnable()
	{
		if (scrollPivot == null)
		{
			CreateGUI();
		}
		BackgroundMask.Show(true, this, sortingLayer, transform, new Vector3(0f, 0f, 0.1f));
		Singleton<KeyListener>.Instance.GrabFocus(this);
		KeyListener.keyReleased += HandleKeyReleased;
	}

	private void OnDisable()
	{
		if (BackgroundMask.Instantiated)
		{
			BackgroundMask.Show(false, this, string.Empty);
		}
		if (Singleton<KeyListener>.IsInstantiated())
		{
			Singleton<KeyListener>.Instance.ReleaseFocus(this);
			KeyListener.keyReleased -= HandleKeyReleased;
		}
	}

	private void OnDestroy()
	{
		if (!AtlasMaterials.IsInstantiated || darkMaterials == null)
		{
			return;
		}
		foreach (KeyValuePair<string, Material> darkMaterial in darkMaterials)
		{
			if (darkMaterial.Value != null)
			{
				AtlasMaterials.Instance.RemoveMaterialInstance(darkMaterial.Value);
			}
		}
	}

	public static PartListing Create()
	{
		if (instance != null)
		{
			return instance;
		}
		instance = UnityEngine.Object.Instantiate(WPFMonoBehaviour.gameData.m_partListing).GetComponent<PartListing>();
		return instance;
	}

	private void HandleKeyReleased(KeyCode key)
	{
		if (key == KeyCode.Escape)
		{
			Close();
		}
	}

	public void CreateSelectionIcons()
	{
		foreach (KeyValuePair<BasePart.PartType, PartData> part in parts)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(selectedIcon);
			gameObject.transform.parent = scrollPivot;
			gameObject.name = part.Key.ToString();
			SetSortingLayer(gameObject, sortingLayer);
		}
	}

	public void UpdateSelectionIcon(BasePart.PartType partType, string partName)
	{
		if (parts.ContainsKey(partType))
		{
			parts[partType].UpdateSelectionIcon(partName);
		}
	}

	public void PlaySelectionAudio(BasePart.PartType partType, string partName)
	{
		if (parts.ContainsKey(partType))
		{
			parts[partType].PlaySelectionAudio(partName);
		}
	}

	public void OpenList()
	{
		SetPartScope(null);
		Open(null);
	}

	public void SetPartScope(List<BasePart.PartType> partScope)
	{
		customPartScope = partScope;
		if (customPartScope == null)
		{
			toggleButton.SetActive(false);
			showAll = true;
		}
		else
		{
			showAll = true;
			toggleButton.SetActive(true);
			ToggleScope();
		}
	}

	public void ToggleScope()
	{
		if (!isInit)
		{
			Init();
		}
		ClearNewTags(toggleButton);
		showAll = !showAll;
		int num = 0;
		int num2 = 0;
		columns.Clear();
		DisableEmptyIcons();
		if (showAll)
		{
			for (int i = 0; i < partOrder.Count; i++)
			{
				BasePart.PartType partType = partOrder[i];
				if (ValidPart(partType) && parts.ContainsKey(partType))
				{
					float num3 = (float)num * horizontalPadding + (float)num2 * partPadding;
					RepositionIcons(parts[partType], num3);
					EnablePartIcons(parts[partType], true);
					num2++;
					num += parts[partType].RowWidth();
				}
			}
		}
		else if (!showAll && customPartScope != null)
		{
			for (int j = 0; j < partOrder.Count; j++)
			{
				BasePart.PartType partType2 = partOrder[j];
				if (!ValidPart(partType2) || !parts.ContainsKey(partType2))
				{
					continue;
				}
				if (customPartScope.Contains(partType2))
				{
					float num4 = (float)num * horizontalPadding + (float)num2 * partPadding;
					RepositionIcons(parts[partType2], num4);
					num2++;
					num += parts[partType2].RowWidth();
					EnablePartIcons(parts[partType2], true);
				}
				else
				{
					EnablePartIcons(parts[partType2], false);
				}
			}
		}
		FinalizeColumns();
		toggleButton.transform.Find("Scoped").gameObject.SetActive(!showAll);
		toggleButton.transform.Find("Extended").gameObject.SetActive(showAll);
		targetPosition = GetTargetPosition();
		scrollbarNewTags.Clear();
		scrollbar.ClearNewPartButtons();
		InitNewButtons();
	}

	public void CenterOnPart(BasePart.PartType centerPart)
	{
		if (centerPart == BasePart.PartType.Unknown || (customPartScope != null && customPartScope.Contains(centerPart)))
		{
			this.centerPart = centerPart;
		}
	}

	public void Open(Action onClose, CustomizePartWidget widget = null)
	{
		this.onClose = onClose;
		Init();
		if (widget != null)
		{
			CheckSecretWilfred(widget);			
		}
		gameObject.SetActive(true);
		if (parts != null && parts.ContainsKey(centerPart))
		{
			MoveToPart(parts[centerPart].partInstances[BasePart.PartTier.Regular][0].transform);
		}
		scrollbarNewTags.Clear();
		scrollbar.ClearNewPartButtons();
		InitNewButtons();
	}

	public void Close()
	{
		gameObject.SetActive(false);
		if (onClose != null)
		{
			onClose();
		}
		onClose = null;
	}

	public List<GameObject> GetPartTierInstances(BasePart.PartType partType, BasePart.PartTier partTier)
	{
		if (parts != null && parts.ContainsKey(partType) && parts[partType].partInstances != null && parts[partType].partInstances.ContainsKey(partTier))
		{
			return parts[partType].partInstances[partTier];
		}
		return null;
	}

	public void SetRelativePosition(float x)
	{
		deltaX = 0f;
		targetPosition = GetTargetPosition((0f - Mathf.Abs(LeftLimit - RightLimit)) * x + RightLimit);
	}

	private void FillPartData()
	{
		parts = new Dictionary<BasePart.PartType, PartData>();
		for (int i = 0; i < PartTypeCount; i++)
		{
			BasePart.PartType partType = (BasePart.PartType)i;
			if (ValidPart(partType))
			{
				GameObject part = gameData.GetPart(partType);
				if (part != null)
				{
					parts.Add(partType, new PartData(part.GetComponent<BasePart>(), this));
				}
			}
		}
	}

	private void ReadPartOrder()
	{
		partOrder = new List<BasePart.PartType>();
		string text = gameData.m_partOrderList.text;
		string[] array = text.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				try
				{
					partOrder.Add((BasePart.PartType)Enum.Parse(typeof(BasePart.PartType), array[i]));
				}
				catch (Exception)
				{
				}
			}
		}
	}

	private bool ValidPart(BasePart.PartType type)
	{
		int result;
		switch (type)
		{
		case BasePart.PartType.Pumpkin:
			return GameProgress.HasKey("SecretPumpkin");
		default:
			result = ((type != BasePart.PartType.TimeBomb) ? 1 : 0);
			break;
		case BasePart.PartType.Unknown:
		case BasePart.PartType.JetEngine:
		case BasePart.PartType.ObsoleteWheel:
		case BasePart.PartType.MAX:
			result = 0;
			break;
		}
		return (byte)result != 0;
	}

	private void ClearGUI()
	{
		if (scrollPivot != null)
		{
			UnityEngine.Object.Destroy(scrollPivot.gameObject);
		}
		columns.Clear();
		for (int i = 0; i < PartTypeCount; i++)
		{
			if (parts.ContainsKey((BasePart.PartType)i))
			{
				parts[(BasePart.PartType)i].ClearPartRoots();
			}
		}
	}

	private void CreateGUI()
	{
		ClearNewbuttons();
		columns.Clear();
		int num = 0;
		int num2 = 0;
		GameObject gameObject = new GameObject("Pivot");
		gameObject.transform.parent = transform;
		gameObject.transform.localPosition = Vector3.zero;
		scrollPivot = gameObject.transform;
		for (int i = 0; i < partOrder.Count; i++)
		{
			BasePart.PartType partType = partOrder[i];
			if (ValidPart(partType))
			{
				float num3 = (float)num * horizontalPadding + (float)num2 * partPadding;
				PartData partData = parts[partType];
				CreatePartIcons(partData, num3, gameObject.transform, newButtons);
				num2++;
				num += partData.RowWidth();
			}
		}
		FinalizeColumns();
		scrollPivot.localPosition = new Vector3(GetTargetPosition(), scrollPivot.localPosition.y, scrollPivot.localPosition.z);
		targetPosition = GetTargetPosition();
		InitNewButtons();
	}

	private void CreatePartIcons(PartData data, float xPos, Transform parent, List<GameObject> newButtons)
	{
		for (int i = 0; i < PartTierCount - 1; i++)
		{
			for (int j = 0; j < data.RowWidth(); j++)
			{
				int index = j;
				Vector3 localPosition = new Vector3(xPos + (float)index * horizontalPadding, (float)(PartTierCount / 2) - (float)i * verticalPadding + verticalPadding);
				localPosition.y += ((i != 0) ? 0f : firstRowPadding);
				BasePart.PartTier tier = (BasePart.PartTier)i;
				bool flag;
				if (tier == BasePart.PartTier.Epic)
				{
					flag = index < data.PartCount(tier) || data.PartCount(BasePart.PartTier.Legendary) > 0;
					if (index >= data.PartCount(tier))
					{
						index -= data.PartCount(tier);
						tier = BasePart.PartTier.Legendary;
					}
				}
				else
				{
					flag = index < data.PartCount(tier);
				}
				if (!columns.Contains(localPosition.x))
				{
					columns.Add(localPosition.x);
				}
				if (!flag)
				{
					continue;
				}
				GameObject bg = UnityEngine.Object.Instantiate(GetIconBackground(tier));
				bg.transform.parent = parent;
				bg.transform.localPosition = localPosition;
				Sprite icon = data.GetIcon(tier, index);
				GameObject icon2 = null;
				if (icon != null)
				{
					icon2 = UnityEngine.Object.Instantiate(icon.gameObject);
					icon2.transform.parent = bg.transform;
					icon2.transform.localPosition = new Vector3(0f, 0f, -0.1f);
					icon2.transform.localScale = Vector3.one * iconScale;
				}
				if (tier != BasePart.PartTier.Regular)
				{
					ToGray(bg, !CustomizationManager.IsPartUnlocked(data.parts[tier][index]));
				}
				data.AddPartRoot(tier, bg);
				Button button = bg.GetComponentInChildren<Button>();
				GameObjectEvents gameObjectEvents = bg.AddComponent<GameObjectEvents>();
				gameObjectEvents.OnEnabled = (Action<bool>)Delegate.Combine(gameObjectEvents.OnEnabled, (Action<bool>)delegate(bool enabled)
				{
					if (enabled)
					{
						if (tier != BasePart.PartTier.Regular)
						{
							bool flag2 = CustomizationManager.IsPartUnlocked(data.parts[tier][index]);
							ToGray(bg, !flag2);
							Collider component = bg.GetComponent<Collider>();
							component.enabled = flag2;
							button.enabled = flag2;
							if (tier == BasePart.PartTier.Legendary)
							{
								if ((bool)icon2)
								{
									icon2.SetActive(flag2);
								}
								bg.transform.Find("QuestionMark").gameObject.SetActive(!flag2);
							}
							int lastUsedPartIndex = CustomizationManager.GetLastUsedPartIndex(data.PartType);
							data.UpdateSelectionIcon(gameData.GetCustomPart(data.PartType, lastUsedPartIndex).name);
							ClearNewTags(bg);
						}
					}
				});
				gameObjectEvents.OnVisible = (Action<bool>)Delegate.Combine(gameObjectEvents.OnVisible, (Action<bool>)delegate(bool visible)
				{
					button.enabled = visible;
				});
				SetSortingLayer(bg, sortingLayer);
			}
		}
	}

	private void EnablePartIcons(PartData data, bool enable)
	{
		if (data.SelectedIcon != null)
		{
			data.SelectedIcon.gameObject.SetActive(enable);
		}
		for (int i = 0; i < PartTierCount; i++)
		{
			BasePart.PartTier key = (BasePart.PartTier)i;
			if (data.partInstances != null && data.partInstances.ContainsKey(key))
			{
				for (int j = 0; j < data.partInstances[key].Count; j++)
				{
					data.partInstances[key][j].SetActive(enable);
				}
			}
		}
	}

	private void RepositionIcons(PartData data, float xPos)
	{
		for (int i = 0; i < PartTierCount - 1; i++)
		{
			for (int j = 0; j < data.RowWidth(); j++)
			{
				int index = j;
				BasePart.PartTier tier = (BasePart.PartTier)i;
				Vector3 localPosition = new Vector3(xPos + (float)index * horizontalPadding, (float)(PartTierCount / 2) - (float)i * verticalPadding + verticalPadding);
				localPosition.y += ((i != 0) ? 0f : firstRowPadding);
				if (!columns.Contains(localPosition.x))
				{
					columns.Add(localPosition.x);
				}
				if (tier == BasePart.PartTier.Epic && index >= data.PartCount(tier))
				{
					index -= data.PartCount(tier);
					tier = BasePart.PartTier.Legendary;
				}
				if (!data.partInstances.ContainsKey(tier) || index >= data.partInstances[tier].Count)
				{
					continue;
				}
				data.partInstances[tier][index].transform.localPosition = localPosition;
				if (!CustomizationManager.IsPartNew(data.parts[tier][index]))
				{
					continue;
				}
				PartData data_ = data;
			}
		}
		int lastUsedPartIndex = CustomizationManager.GetLastUsedPartIndex(data.PartType);
		data.UpdateSelectionIcon(gameData.GetCustomPart(data.PartType, lastUsedPartIndex).name);
	}

	private void ClearNewbuttons()
	{
		while (newButtons.Count > 0)
		{
			UnityEngine.Object.Destroy(newButtons[0]);
			newButtons.RemoveAt(0);
		}
		scrollbarNewTags.Clear();
		scrollbar.ClearNewPartButtons();
	}

	private void ClearNewTags(GameObject go)
	{
		Transform transform = go.transform.Find("NewContentTag");
		if (!(transform != null))
		{
			return;
		}
		for (int i = 0; i < transform.transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (child.name == "NewTag")
			{
				child.parent = null;
				UnityEngine.Object.Destroy(child.gameObject);
				i--;
			}
		}
	}

	private void InitNewButtons()
	{
		for (int i = 0; i < newButtons.Count; i++)
		{
			if (newButtons[i] == null)
			{
				newButtons.RemoveAt(i--);
			}
			else if (newButtons[i].activeInHierarchy && !(newButtons[i].transform.parent == null) && !(newButtons[i].transform.parent.parent == null))
			{
				GameObject value = scrollbar.SetNewPartButton(CalculateRelativePosition(RightLimit - newButtons[i].transform.parent.parent.localPosition.x));
				scrollbarNewTags.Add(newButtons[i].transform.parent.parent.gameObject, value);
			}
		}
	}

	private void ToDark(GameObject go, bool dark)
	{
		Renderer[] componentsInChildren = go.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (!(componentsInChildren[i].gameObject.name == "NewTag") && !(componentsInChildren[i].gameObject.name == "New") && !(componentsInChildren[i].gameObject.name == "KingsFavorite"))
			{
				componentsInChildren[i].sharedMaterial = ((!dark) ? GetNormalMaterial(componentsInChildren[i].sharedMaterial) : GetDarkMaterial(componentsInChildren[i].sharedMaterial));
			}
		}
	}

	private void ToGray(GameObject go, bool gray)
	{
		Renderer[] componentsInChildren = go.GetComponentsInChildren<Renderer>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (!(componentsInChildren[i].gameObject.name == "NewTag") && !(componentsInChildren[i].gameObject.name == "New") && !(componentsInChildren[i].gameObject.name == "KingsFavorite") && (!gray || !IsGrayMaterial(componentsInChildren[i].sharedMaterial)))
			{
				componentsInChildren[i].sharedMaterial = ((!gray) ? GetNormalMaterial(componentsInChildren[i].sharedMaterial) : GetGreyMaterial(componentsInChildren[i].sharedMaterial));
			}
		}
	}

	private void SetSortingLayer(GameObject go, string layer)
	{
		Renderer[] componentsInChildren = go.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].sortingLayerName = layer;
		}
	}

	private Material GetDarkMaterial(Material mat)
	{
		if (darkMaterials.ContainsKey(mat.name))
		{
			return darkMaterials[mat.name];
		}
		Material material = new Material(mat);
		AtlasMaterials.Instance.AddMaterialInstance(material);
		material.color = ((!IsGrayMaterial(mat)) ? darken : darkenGray);
		darkMaterials.Add(mat.name, material);
		if (!normalMaterials.ContainsKey(mat.name))
		{
			normalMaterials.Add(material.name, mat);
		}
		return material;
	}

	private Material GetNormalMaterial(Material mat)
	{
		if (normalMaterials.ContainsKey(mat.name))
		{
			return normalMaterials[mat.name];
		}
		return mat;
	}

	private GameObject GetIconBackground(BasePart.PartTier tier)
	{
		switch (tier)
		{
		default:
			return regularIcon;
		case BasePart.PartTier.Common:
			return commonIcon;
		case BasePart.PartTier.Rare:
			return rareIcon;
		case BasePart.PartTier.Epic:
			return epicIcon;
		case BasePart.PartTier.Legendary:
			return legendaryIcon;
		}
	}

	private void DisableEmptyIcons()
	{
		for (int i = 0; i < emptyParts.Count; i++)
		{
			if (emptyParts[i] == null)
			{
				emptyParts.RemoveAt(i--);
			}
			else
			{
				emptyParts[i].SetActive(false);
			}
		}
	}

	private GameObject GetUnusedEmptyIcon()
	{
		for (int i = 0; i < emptyParts.Count; i++)
		{
			if (!(emptyParts[i] == null) && !emptyParts[i].activeSelf)
			{
				return emptyParts[i];
			}
		}
		return UnityEngine.Object.Instantiate(emptyIcon);
	}

	private void RecalculateTotalWidth()
	{
		if (columns == null || columns.Count == 0)
		{
			totalWidth = 0f;
			return;
		}

		float minX = columns[0];
		float maxX = columns[0];
		for (int i = 1; i < columns.Count; i++)
		{
			if (columns[i] < minX)
			{
				minX = columns[i];
			}
			if (columns[i] > maxX)
			{
				maxX = columns[i];
			}
		}

		totalWidth = Mathf.Max(0f, maxX - minX);
	}

	private void FinalizeColumns()
	{
		columns.Sort();
		for (int i = columns.Count - 1; i > 0; i--)
		{
			if (Mathf.Approximately(columns[i], columns[i - 1]))
			{
				columns.RemoveAt(i);
			}
		}
		RecalculateTotalWidth();
	}

	private void Update()
	{
		GuiManager.Pointer pointer = GuiManager.GetPointer();
		if (pointer.dragging && !interacting && PointerIsTouching(pointer.position))
		{
			lastInputPos = pointer.position;
			interacting = true;
			if (OnPartListDragBegin != null)
			{
				OnPartListDragBegin();
			}
		}
		if (pointer.dragging && interacting)
		{
			Vector3 vector = WPFMonoBehaviour.hudCamera.ScreenToWorldPoint(lastInputPos);
			Vector3 vector2 = WPFMonoBehaviour.hudCamera.ScreenToWorldPoint(pointer.position);
			lastInputPos = pointer.position;
			deltaX = vector2.x - vector.x;
			lastMovement += Mathf.Abs(deltaX);
			if (Mathf.Abs(deltaX) > 0f)
			{
				Move(deltaX);
			}
		}
		if (pointer.up && interacting)
		{
			interacting = false;
			lastMovement = 0f;
		}
		if (!interacting)
		{
			if (Mathf.Abs(deltaX) > 0.1f)
			{
				Move(deltaX);
				deltaX -= deltaX / (float)momentumSlide;
			}
			else
			{
				float num = scrollPivot.localPosition.x - targetPosition;
				float num2 = Mathf.SmoothDamp(num, 0f, ref xVelocity, 0.2f);
				Move(num2 - num, false);
			}
		}
	}

	private bool PointerIsTouching(Vector3 pointerPos)
	{
		Vector3 vector = transform.InverseTransformPoint(WPFMonoBehaviour.hudCamera.ScreenToWorldPoint(pointerPos));
		return vector.y < 6.5f && vector.y > -6f;
	}

	private void Move(float delta, bool checkTarget = true)
	{
		if (checkTarget && scrollPivot.localPosition.x < LeftLimit - limitMargin && delta < 0f)
		{
			deltaX = 0f;
			targetPosition = GetTargetPosition();
		}
		else if (checkTarget && scrollPivot.localPosition.x > RightLimit + limitMargin && delta > 0f)
		{
			deltaX = 0f;
			targetPosition = GetTargetPosition();
		}
		else
		{
			scrollPivot.localPosition = new Vector3(scrollPivot.localPosition.x + delta, scrollPivot.localPosition.y, scrollPivot.localPosition.z);
			if (OnPartListingMoved != null)
			{
				OnPartListingMoved(CalculateRelativePosition(scrollPivot.localPosition.x));
			}
		}
		if (checkTarget)
		{
			targetPosition = GetTargetPosition();
		}
	}

	private void MoveToPart(Transform targetTf)
	{
		if (!(targetTf == null))
		{
			targetPosition = GetTargetPosition(0f - targetTf.localPosition.x);
			float num = scrollPivot.localPosition.x - targetPosition;
			deltaX = 0f;
			Move(0f - num, false);
		}
	}

	private float GetTargetPosition(float forPosition)
	{
		if (columns == null || columns.Count == 0)
		{
			return Mathf.Clamp(forPosition, LeftLimit, RightLimit);
		}

		int bestIndex = 0;
		float bestDistance = float.MaxValue;

		for (int i = 0; i < columns.Count; i++)
		{
			float candidatePivotX = RightLimit - columns[i];
			float distance = Mathf.Abs(forPosition - candidatePivotX);
			if (distance < bestDistance)
			{
				bestDistance = distance;
				bestIndex = i;
			}
		}

		float snappedX = RightLimit - columns[bestIndex];
		return Mathf.Clamp(snappedX, LeftLimit, RightLimit);
	}

	private float GetTargetPosition()
	{
		return GetTargetPosition(scrollPivot.localPosition.x);
	}

	private Material GetGreyMaterial(Material material)
	{
		AtlasMaterials atlasMaterials = AtlasMaterials.Instance;
		for (int i = 0; i < atlasMaterials.NormalMaterials.Count; i++)
		{
			if (material.name.Equals(atlasMaterials.NormalMaterials[i].name))
			{
				if (!normalMaterials.ContainsKey(atlasMaterials.GrayMaterials[i].name))
				{
					normalMaterials.Add(atlasMaterials.GrayMaterials[i].name, material);
				}
				return atlasMaterials.GrayMaterials[i];
			}
		}
		for (int j = 0; j < atlasMaterials.NormalMaterials.Count; j++)
		{
			if (material.name.Equals(atlasMaterials.RenderQueueMaterials[j].name))
			{
				if (!normalMaterials.ContainsKey(atlasMaterials.GrayMaterials[j].name))
				{
					normalMaterials.Add(atlasMaterials.GrayMaterials[j].name, material);
				}
				return atlasMaterials.GrayMaterials[j];
			}
		}
		if (!normalMaterials.ContainsKey(grayMaterial.name))
		{
			normalMaterials.Add(grayMaterial.name, material);
		}
		return grayMaterial;
	}

	private bool IsGrayMaterial(Material material)
	{
		AtlasMaterials atlasMaterials = AtlasMaterials.Instance;
		for (int i = 0; i < atlasMaterials.GrayMaterials.Count; i++)
		{
			if (material.name.Equals(atlasMaterials.GrayMaterials[i].name))
			{
				return true;
			}
		}
		return material.name.Contains("Gray");
	}

	private float CalculateRelativePosition(float position)
	{
		float num = Mathf.Abs(position - RightLimit);
		float num2 = Mathf.Abs(LeftLimit - RightLimit);
		if (num2 == 0f)
		{
			return 0.5f;
		}
		if (position > RightLimit)
		{
			return Mathf.Clamp01(0f - num / num2);
		}
		return Mathf.Clamp01(num / num2);
	}
}
