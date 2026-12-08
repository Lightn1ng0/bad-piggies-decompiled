using UnityEngine;

public class SettingsPopup : TextDialog
{
	[SerializeField] private SpriteRenderer[] _spriteRenderers;
	[SerializeField] private UnityEngine.Sprite[] _sprites;
	[SerializeField] private GameObject _hdBadge;

	protected override void Awake()
	{
		base.Awake();
		RefreshAllSprites();
		Close();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
	}

	public new void Open()
	{
		base.Open();
		RefreshAllSprites();
	}

	public new void Close()
	{
		base.Close();
	}

	// 0 - Cosmetics ("Cosmetics": 0 = OFF, 1 = ON)
	public void ToggleCosmetics()
	{
		bool nextState = !IsCosmeticsOn();
		PlayerPrefs.SetInt("Cosmetics", nextState ? 1 : 0);
		PlayerPrefs.Save();
		UpdateSprite(0, nextState);
	}

	// 1 - Cosmetics (Menu) ("CustomMenuContraptions": 0 = OFF, 1 = ON)
	public void ToggleMenuCosmetics()
	{
		bool nextState = !IsMenuCosmeticsOn();
		PlayerPrefs.SetInt("CustomMenuContraptions", nextState ? 1 : 0);
		PlayerPrefs.Save();
		UpdateSprite(1, nextState);
	}

	// 2 - Old Music ("NewMusic": 0 = Old Music ON, 1 = Old Music OFF)
	public void ToggleOldMusic()
	{
		bool nextOldMusicOn = !IsOldMusicOn();
		PlayerPrefs.SetInt("NewMusic", nextOldMusicOn ? 0 : 1);
		PlayerPrefs.Save();

		MusicManager music = FindAnyObjectByType<MusicManager>();
		if (music != null)
		{
			music.RefreshMenu();
		}

		UpdateSprite(2, nextOldMusicOn);
	}

	// 3 - Old Episode Menu ("legacy": true = ON, false = OFF)
	public void ToggleOldEpisodeMenu()
	{
		bool nextState = !IsOldEpisodeMenuOn();
		GameProgress.SetBool("legacy", nextState);
		GameProgress.Save();
		UpdateSprite(3, nextState);
	}

	// 4 - HD Badge ("HDBADGE": 1 = ON, 0 = OFF)
	public void ToggleHdBadge()
	{
		bool nextState = !IsHdBadgeOn();
		PlayerPrefs.SetInt("HDBADGE", nextState ? 1 : 0);
		PlayerPrefs.Save();
		_hdBadge.SetActive(nextState);
		UpdateSprite(4, nextState);
	}

	// 5 - Episode Animations ("animx": 0 = ON, 1 = OFF)
	public void ToggleEpisodeAnimations()
	{
		bool nextState = !IsEpisodeAnimationsOn();
		PlayerPrefs.SetInt("animx", nextState ? 0 : 1);
		PlayerPrefs.Save();
		UpdateSprite(5, nextState);
	}

	// 6 - Old Splash ("newsplash": 1 = New Splash ON / Old Splash OFF; 0 = Old Splash ON)
	public void ToggleOldSplash()
	{
		bool nextOldSplashOn = !IsOldSplashOn();
		PlayerPrefs.SetInt("newsplash", nextOldSplashOn ? 0 : 1);
		PlayerPrefs.Save();
		UpdateSprite(6, nextOldSplashOn);
	}

	// 7 - Old Toggle ("legacytoggle": true = ON, false = OFF)
	public void ToggleOldToggle()
	{
		bool nextState = !IsOldToggleOn();
		GameProgress.SetBool("legacytoggle", nextState);
		GameProgress.Save();
		UpdateSprite(7, nextState);
	}

	public void RefreshAllSprites()
	{
		UpdateSprite(0, IsCosmeticsOn());
		UpdateSprite(1, IsMenuCosmeticsOn());
		UpdateSprite(2, IsOldMusicOn());
		UpdateSprite(3, IsOldEpisodeMenuOn());
		UpdateSprite(4, IsHdBadgeOn());
		UpdateSprite(5, IsEpisodeAnimationsOn());
		UpdateSprite(6, IsOldSplashOn());
		UpdateSprite(7, IsOldToggleOn());
	}

	private void UpdateSprite(int index, bool isOn)
	{
		if (_spriteRenderers == null || index < 0 || index >= _spriteRenderers.Length)
		{
			return;
		}

		SpriteRenderer renderer = _spriteRenderers[index];
		if (renderer == null || _sprites == null)
		{
			return;
		}

		int spriteIndex = isOn ? 0 : 1;
		if (spriteIndex >= 0 && spriteIndex < _sprites.Length && _sprites[spriteIndex] != null)
		{
			renderer.sprite = _sprites[spriteIndex];
		}
	}

	private static bool IsCosmeticsOn() => PlayerPrefs.GetInt("Cosmetics", 0) != 0;
	private static bool IsMenuCosmeticsOn() => PlayerPrefs.GetInt("CustomMenuContraptions", 0) != 0;
	private static bool IsOldMusicOn() => PlayerPrefs.GetInt("NewMusic", 0) == 0;
	private static bool IsOldEpisodeMenuOn() => GameProgress.GetBool("legacy");
	private static bool IsHdBadgeOn() => PlayerPrefs.GetInt("HDBADGE", 0) == 1;
	private static bool IsEpisodeAnimationsOn() => PlayerPrefs.GetInt("animx", 0) == 0;
	private static bool IsOldSplashOn() => PlayerPrefs.GetInt("newsplash", 0) != 1;
	private static bool IsOldToggleOn() => GameProgress.GetBool("legacytoggle");
}