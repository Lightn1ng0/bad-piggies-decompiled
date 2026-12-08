using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SplashScreenSequence : MonoBehaviour
{
	[Serializable]
	public class SplashFrame
	{
		public GameObject m_splash;

		public float m_time;
	}

	private const string DOWNLOAD_FILES = "ASSET_DOWNLOAD_FILES";

	private const string CHECKING_FILES = "ASSET_CHECKING_FILES";

	public List<SplashFrame> m_splashes = new List<SplashFrame>();

	private TextMesh[] labelText;

	private const string ASSET_DOWNLOAD_LABEL_PREFAB = "Splashes/Sequences/AssetDownloadContainer";

	private string currentLocaleKey = string.Empty;

	private void Start()
	{
		StartCoroutine(RunStartUpChecks());
	}


	private IEnumerator RunStartUpChecks()
	{
		yield return StartCoroutine(WaitBundlesToDownload());
		LoadMainMenu();
	}

	private IEnumerator WaitBundlesToDownload()
	{
		while (!Bundle.initialized)
		{
			yield return null;
		}
		while (Bundle.checkingBundles)
		{
			yield return null;
		}
	}

	private void LoadMainMenu()
	{
		GameProgress.SetBool("ChiefPigExploded", true);
		GameProgress.SetSandboxUnlocked("S-M", true);
		GameProgress.SetSandboxUnlocked("S-F", true);
		UnlockParts(BasePart.PartTier.Common, CustomizationManager.PartFlags.Locked | CustomizationManager.PartFlags.Craftable);
		UnlockParts(BasePart.PartTier.Rare, CustomizationManager.PartFlags.Locked | CustomizationManager.PartFlags.Craftable);
		UnlockParts(BasePart.PartTier.Epic, CustomizationManager.PartFlags.Locked | CustomizationManager.PartFlags.Craftable);
		UnlockParts(BasePart.PartTier.Legendary, CustomizationManager.PartFlags.Locked | CustomizationManager.PartFlags.Craftable);
		UnityEngine.Object.Destroy(this);
		Singleton<GameManager>.Instance.LoadMainMenu(true);
	}

	private void UnlockParts(BasePart.PartTier tier, CustomizationManager.PartFlags flags)
	{
		List<BasePart> allTierParts = CustomizationManager.GetAllTierParts(tier, flags);
		if (allTierParts != null && allTierParts.Count != 0)
		{
			for (int i = 0; i < allTierParts.Count; i++)
			{
				CustomizationManager.UnlockPart(allTierParts[i], "Cheat");
			}
		}
	}

}
