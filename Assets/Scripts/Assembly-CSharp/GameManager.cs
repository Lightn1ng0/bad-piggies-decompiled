using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
	public enum GameState
	{
		Undefined = 0,
		MainMenu = 1,
		EpisodeSelection = 2,
		LevelSelection = 3,
		Level = 4,
		Cutscene = 5,
		CheatsPanel = 6,
		StarLevelCutscene = 7,
		SandboxLevelSelection = 8,
		RaceLevelSelection = 9,
		KingPigFeeding = 10,
		WorkShop = 11,
		CakeRaceMenu = 12
	}

	public enum EpisodeType
	{
		Undefined = 0,
		Normal = 1,
		Sandbox = 2,
		Race = 3
	}

	[SerializeField]
	private GameData m_gameData;

	[SerializeField]
	private LevelRewardData m_levelRewardData;

	private GameState m_prevGameState;

	private GameState m_gameState;

	private GameState m_loadingLevelGameState;

	private int m_currentLevel;

	private int m_currentEpisodeIndex;

	private int m_pagesComingSoonBitmask;

	private EpisodeType m_currentEpisodeType;

	private string m_currentSandboxIdentifier;

	private string m_currentRaceLevelIdentifier;

	private string m_currentLevelName = string.Empty;

	private string m_currentEpisode = string.Empty;

	private List<EpisodeLevelInfo> m_levels = new List<EpisodeLevelInfo>();

	private SandboxSelector m_sandboxSelector;

	private List<int> m_starlevelLimits = new List<int>();

	private string m_openingCutscene;

	private string m_endingCutscene;

	private string m_midCutscene;

	private bool m_isCutsceneStartedFromLevelSelection;

	private bool m_openLevel;

	private int m_openLevelIndex;

	private const string StubLevelName = "LevelStub";

	public GameData gameData
	{
		get
		{
			return m_gameData;
		}
	}

	public static bool Initialized
	{
		get
		{
			return Singleton<GameManager>.instance != null && Singleton<GameManager>.instance.m_gameData != null;
		}
	}

	public EpisodeType CurrentEpisodeType
	{
		get
		{
			return m_currentEpisodeType;
		}
	}

	public string CurrentEpisode
	{
		get
		{
			return m_currentEpisode;
		}
	}

	public int CurrentEpisodeIndex
	{
		get
		{
			return m_currentEpisodeIndex;
		}
	}

	public int CurrentLevel
	{
		get
		{
			return m_currentLevel;
		}
	}

	public string CurrentLevelLabel
	{
		get
		{
			if (m_currentEpisodeType == EpisodeType.Normal)
			{
				return LevelSelector.DifferentiatedLevelLabel(m_currentLevel);
			}
			if (m_currentEpisodeType == EpisodeType.Sandbox)
			{
				return m_currentSandboxIdentifier.Substring(2);
			}
			if (m_currentEpisodeType == EpisodeType.Race)
			{
				return m_currentRaceLevelIdentifier.Substring(2);
			}
			return "X";
		}
	}

	public string CurrentEpisodeLabel
	{
		get
		{
			if (m_currentEpisodeType == EpisodeType.Normal)
			{
				for (int i = 0; i < m_gameData.m_episodeLevels.Count; i++)
				{
					if (m_gameData.m_episodeLevels[i].Name == m_currentEpisode)
					{
						return m_gameData.m_episodeLevels[i].Label;
					}
				}
			}
			else
			{
				if (m_currentEpisodeType == EpisodeType.Sandbox)
				{
					return "S";
				}
				if (m_currentEpisodeType == EpisodeType.Race)
				{
					return "R";
				}
			}
			return "X";
		}
	}

	public string CurrentLevelIdentifier
	{
		get
		{
			string empty = string.Empty;
			try
			{
				empty = ((m_gameState == GameState.CakeRaceMenu) ? "CakeRaceMenu" : ((m_gameState == GameState.WorkShop) ? "WorkShop" : ((m_gameState == GameState.KingPigFeeding) ? "Feed" : ((m_currentEpisodeType == EpisodeType.Normal) ? (CurrentEpisodeLabel + "-" + CurrentLevelLabel) : ((m_currentEpisodeType == EpisodeType.Sandbox) ? ((m_gameState != GameState.Level) ? m_currentEpisode : m_currentSandboxIdentifier) : ((m_currentEpisodeType != EpisodeType.Race) ? SceneManager.GetActiveScene().name : m_currentRaceLevelIdentifier))))));
			}
			catch
			{
				empty = SceneManager.GetActiveScene().name;
			}
			return (!string.IsNullOrEmpty(empty)) ? empty : "none";
		}
	}

	public string CurrentSceneName
	{
		get
		{
			if (m_gameState == GameState.Level)
			{
				return m_currentLevelName;
			}
			return SceneManager.GetActiveScene().name;
		}
	}

	public string ScreenFlurryIdentifier
	{
		get
		{
			if (m_gameState == GameState.Level)
			{
				return CurrentLevelIdentifier;
			}
			if (m_gameState == GameState.LevelSelection)
			{
				int num = 0;
				GameObject gameObject = GameObject.Find("LevelSelector");
				if ((bool)gameObject)
				{
					num = gameObject.GetComponent<LevelSelector>().CurrentPage;
				}
				string text = string.Empty;
				if (m_currentEpisodeType == EpisodeType.Normal)
				{
					text = m_gameData.m_episodeLevels[m_currentEpisodeIndex].FlurryID;
				}
				else if (m_currentEpisodeType == EpisodeType.Sandbox)
				{
					text = "SB";
				}
				else if (m_currentEpisodeType == EpisodeType.Race)
				{
					text = "Race";
				}
				return text + " " + num + "/3";
			}
			return GetGameState().ToString();
		}
	}

	public bool OverrideInFlightMusic
	{
		get
		{
			return m_gameData.m_episodeLevels[m_currentEpisodeIndex].OverrideInFlightMusic;
		}
	}

	public GameObject OverriddenInFlightMusic
	{
		get
		{
			if (m_currentEpisodeType == EpisodeType.Normal)
			{
				return m_gameData.m_episodeLevels[m_currentEpisodeIndex].InFlightMusic;
			}
			return m_gameData.commonAudioCollection.InFlightMusic;
		}
	}

	public bool OverrideBuildMusic
	{
		get
		{
			return m_gameData.m_episodeLevels[m_currentEpisodeIndex].OverrideBuildMusic;
		}
	}

	public GameObject OverriddenBuildMusic
	{
		get
		{
			if (m_currentEpisodeType == EpisodeType.Normal)
			{
				return m_gameData.m_episodeLevels[m_currentEpisodeIndex].BuildingMusic;
			}
			return m_gameData.commonAudioCollection.BuildMusic;
		}
	}

	public string OpeningCutscene
	{
		get
		{
			return m_openingCutscene;
		}
	}

	public string EndingCutscene
	{
		get
		{
			return m_endingCutscene;
		}
	}

	public string MidCutscene
	{
		get
		{
			return m_midCutscene;
		}
	}

	public bool IsCutsceneStartedFromLevelSelection
	{
		get
		{
			return m_isCutsceneStartedFromLevelSelection;
		}
	}

	public int LevelCount
	{
		get
		{
			return m_levels.Count;
		}
	}

	public string SandboxToOpenForCurrentLevel
	{
		get
		{
			foreach (LevelRewardData.SandboxUnlock sandboxUnlock in m_levelRewardData.sandboxUnlocks)
			{
				if (sandboxUnlock.levelIdentifier == CurrentLevelIdentifier)
				{
					return sandboxUnlock.sandboxIdentifier;
				}
			}
			return string.Empty;
		}
	}

	public bool IsInGame()
	{
		return m_gameState == GameState.Level;
	}

	public GameState GetPrevGameState()
	{
		return m_prevGameState;
	}

	public GameState GetGameState()
	{
		return m_gameState;
	}

	private void OnSceneLoaded(Scene scene, LoadSceneMode loadSceneMode)
	{
		if (m_openLevel)
		{
			LoadLevel(m_openLevelIndex);
			m_openLevel = false;
		}
	}

	public bool IsNextPageComingSoon()
	{
		return (CurrentLevel + 1 == 14 && m_pagesComingSoonBitmask > 0) || (CurrentLevel + 1 == 29 && m_pagesComingSoonBitmask > 1);
	}

	public void SetLoadingLevelGameState(GameState state)
	{
		m_loadingLevelGameState = state;
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<LevelUnloadNotifier>();
	}

	public void OpenEpisode(LevelSelector episodeLevels)
	{
		m_currentEpisode = SceneManager.GetActiveScene().name;
		m_currentEpisodeType = EpisodeType.Normal;
		m_currentEpisodeIndex = episodeLevels.EpisodeIndex;
		m_openingCutscene = episodeLevels.OpeningCutscene;
		m_midCutscene = episodeLevels.MidCutscene;
		m_endingCutscene = episodeLevels.EndingCutscene;
		m_levels = new List<EpisodeLevelInfo>(episodeLevels.Levels);
		m_starlevelLimits = new List<int>(episodeLevels.StarLevelLimits);
		m_pagesComingSoonBitmask = Convert.ToInt32(episodeLevels.m_pageTwoComingSoon) + Convert.ToInt32(episodeLevels.m_pageThreeComingSoon);
	}

	public void OpenSandboxEpisode(SandboxSelector sandboxLevels)
	{
		m_currentEpisode = SceneManager.GetActiveScene().name;
		m_sandboxSelector = sandboxLevels;
		m_currentEpisodeType = EpisodeType.Sandbox;
	}

	public void OpenRaceEpisode(RaceLevelSelector raceLevels)
	{
		m_currentEpisode = SceneManager.GetActiveScene().name;
		m_currentEpisodeType = EpisodeType.Race;
	}

	public void CloseEpisode()
	{
		m_currentEpisode = null;
		m_levels.Clear();
	}

	public void OnLevelUnloading()
	{
		if (m_loadingLevelGameState != GameState.Undefined)
		{
			m_prevGameState = m_gameState;
			m_gameState = m_loadingLevelGameState;
			m_loadingLevelGameState = GameState.Undefined;
		}
	}

	public void LoadMainMenu(bool showLoadingScreen)
	{
		Singleton<Loader>.Instance.LoadLevel("MainMenu", GameState.MainMenu, showLoadingScreen);
	}

	public void LoadKingPigFeed(bool showLoadingScreen)
	{
		Singleton<Loader>.Instance.LoadLevel("KingPigFeed", GameState.KingPigFeeding, showLoadingScreen);
	}

	public void LoadWorkshop(bool showLoadingScreen)
	{
		Singleton<Loader>.Instance.LoadLevel("Workshop", GameState.WorkShop, showLoadingScreen);
	}

	public int NextLevel()
	{
		int num = m_currentLevel;
		if (m_currentLevel < m_levels.Count - 1 && m_levels[m_currentLevel + 1] == GetCurrentRowJokerLevel())
		{
			num++;
		}
		if (m_currentLevel < m_levels.Count - 1)
		{
			num++;
		}
		return num;
	}

	public void LoadNextLevel()
	{
		if (m_currentEpisodeType == EpisodeType.Race)
		{
			LoadRaceLevel(NextRaceLevel());
			return;
		}
		int num = NextLevel();
		bool flag = LevelInfo.IsLevelUnlocked(CurrentEpisodeIndex, num);
		bool flag2 = true;
		bool flag3 = false;
		bool flag4 = num % 5 == 0;
		int num2 = num / 5;
		bool flag5 = false;
		bool flag6 = LevelInfo.IsLevelUnlocked(CurrentEpisodeIndex, num2 * 5);
		if (flag4 && !flag5 && !flag6)
		{
			EventManager.Send(new UIEvent(UIEvent.Type.LevelSelection));
		}
		else if (flag3 && !flag2 && flag)
		{
			EventManager.Send(new UIEvent(UIEvent.Type.LevelSelection));
		}
		else
		{
			if (false && GameProgress.GetInt(Singleton<GameManager>.Instance.CurrentSceneName + "_stars") == 3 && GameProgress.GetMinimumLockedLevel(CurrentEpisodeIndex) <= CurrentLevel + 1)
			{
				GameProgress.SetMinimumLockedLevel(CurrentEpisodeIndex, GameProgress.GetMinimumLockedLevel(CurrentEpisodeIndex) + 1);
			}
			m_currentLevel = num;
			LoadLevel(CurrentLevel);
		}
		if (m_currentEpisode != string.Empty)
		{
			int num3 = m_currentLevel / 15;
			int num4 = m_currentLevel / 5;
			if (num4 % 3 == 2 && m_currentLevel % 5 == 3 && !flag2)
			{
				num3++;
			}
			UserSettings.SetInt(m_currentEpisode + "_active_page", num3);
		}
	}

	public void LoadNextLevelAfterCutScene()
	{
		LoadLevel(NextLevel());
	}

	public LevelLoader CurrentLevelLoader()
	{
		string text;
		if (m_currentEpisodeType == EpisodeType.Sandbox)
		{
			text = ((!(m_sandboxSelector == null)) ? m_sandboxSelector.FindLevel(m_currentSandboxIdentifier).m_levelLoaderPath.Remove(0, "Assets/Resources/".Length) : GetSandboxLevelData(m_currentSandboxIdentifier).m_levelLoaderPath.Remove(0, "Assets/Resources/".Length));
		}
		else if (m_currentEpisodeType == EpisodeType.Race)
		{
			text = gameData.FindRaceLevel(m_currentRaceLevelIdentifier).m_levelLoaderPath.Remove(0, "Assets/Resources/".Length);
		}
		else
		{
			if (m_currentLevel >= m_levels.Count)
			{
				return null;
			}
			text = m_levels[m_currentLevel].levelLoaderPath.Remove(0, "Assets/Resources/".Length);
		}
		int startIndex = text.LastIndexOf('.');
		text = text.Remove(startIndex);
		GameObject gameObject = (GameObject)Resources.Load(text, typeof(GameObject));
		return gameObject.GetComponent<LevelLoader>();
	}

	public void LoadLevel(int index)
	{
		m_currentLevel = index;
		m_currentLevelName = m_levels[index].sceneName;
		Singleton<Loader>.Instance.LoadLevel("LevelStub", GameState.Level, true);
	}

	public void LoadLevel(string sceneName)
	{
		for (int i = 0; i < m_levels.Count; i++)
		{
			if (m_levels[i].sceneName == sceneName)
			{
				LoadLevel(i);
				break;
			}
		}
	}

	public void LoadSandboxLevel(string sandboxIdentifier, int sandboxBundleIndex = 0)
	{
		m_currentSandboxIdentifier = sandboxIdentifier;
		if (m_sandboxSelector == null)
		{
			m_currentLevelName = GetSandboxLevelData(sandboxIdentifier).SceneName;
			m_currentEpisodeType = EpisodeType.Sandbox;
		}
		else
		{
			m_currentLevelName = m_sandboxSelector.FindLevelFile(sandboxIdentifier);
		}
		Singleton<Loader>.Instance.LoadLevel("LevelStub", GameState.Level, true);
	}

	private SandboxLevels.LevelData GetSandboxLevelData(string identifier)
	{
		return m_gameData.m_sandboxLevels.GetLevelData(identifier);
	}

	public void LoadRaceLevel(string raceLevelIdentifier)
	{
		m_currentRaceLevelIdentifier = raceLevelIdentifier;
		m_currentLevelName = gameData.FindRaceLevel(raceLevelIdentifier).SceneName;
		m_currentEpisodeType = EpisodeType.Race;
		Singleton<Loader>.Instance.LoadLevel("LevelStub", GameState.Level, true);
	}

	public void LoadRaceLevelFromLevelCompleteMenu(string raceLevelIdentifier)
	{
		RaceLevels.LevelData levelData = gameData.m_raceLevels.GetLevelData(raceLevelIdentifier);
		int levelIndex = gameData.m_raceLevels.GetLevelIndex(raceLevelIdentifier);
		m_currentRaceLevelIdentifier = raceLevelIdentifier;
		m_currentLevelName = levelData.SceneName;
		m_currentEpisode = "RaceLevelSelection";
		m_currentEpisodeType = EpisodeType.Race;
		Singleton<Loader>.Instance.LoadLevel("LevelStub", GameState.Level, true);
	}

	public void LoadUnlockedLevelFromLevelCompleteMenu(string levelName)
	{
		m_currentLevel = GetCurrentRowJokerLevelIndex();
		m_currentLevelName = levelName;
		Singleton<Loader>.Instance.LoadLevel(levelName, GameState.Level, true);
	}

	public void LoadStarLevelTransition(string sceneName)
	{
		for (int i = 0; i < m_levels.Count; i++)
		{
			if (m_levels[i].sceneName == sceneName)
			{
				LoadStarLevelTransition(m_levels[i]);
				break;
			}
		}
	}

	public void LoadStarLevelTransition(EpisodeLevelInfo level)
	{
		if (gameData.m_episodeLevels[m_currentEpisodeIndex].m_showStarLevelTransition)
		{
			m_currentLevel = m_levels.IndexOf(level);
			m_currentLevelName = level.sceneName;
			Singleton<Loader>.Instance.LoadLevel("StarLevelTransition", GameState.StarLevelCutscene, true);
		}
		else
		{
			LoadLevel(level.sceneName);
		}
	}

	public void LoadLevelAfterCutScene(EpisodeLevelInfo level, string cutScene)
	{
		m_currentLevel = m_levels.IndexOf(level);
		m_currentLevelName = level.sceneName;
		Singleton<Loader>.Instance.LoadLevel(cutScene, GameState.Cutscene, true);
	}

	public void LoadStarLevelAfterTransition()
	{
		Singleton<Loader>.Instance.LoadLevel("LevelStub", GameState.Level, true);
	}

	public void LoadSandboxLevelSelection()
	{
		GameTime.Pause(false);
		if (GameProgress.GetBool("legacy"))
		{
			Singleton<Loader>.Instance.LoadLevel("SandboxLevelSelection", GameState.SandboxLevelSelection, true);
		}
		else
		{
			UserSettings.SetBool(CompactEpisodeSelector.IsEpisodeToggledKey, true);
			Singleton<Loader>.Instance.LoadLevel("EpisodeSelection", GameState.EpisodeSelection, true);
		}
	}

	public void LoadRaceLevelSelection()
	{
		GameTime.Pause(false);
		Singleton<Loader>.Instance.LoadLevel("RaceLevelSelection", GameState.RaceLevelSelection, true);
	}

	public void LoadSandboxLevelSelectionAndOpenIapMenu()
	{
		LoadSandboxLevelSelection();
	}

	public void ReloadCurrentLevel(bool showLoadingScreen)
	{
		GameProgress.SetString("REPLAY_LEVEL", SceneManager.GetActiveScene().name);
		Singleton<Loader>.Instance.LoadLevel(SceneManager.GetActiveScene().name, m_gameState, showLoadingScreen);
	}

	public void LoadOpeningCutscene()
	{
		Singleton<Loader>.Instance.LoadLevel(OpeningCutscene, GameState.Cutscene, true);
	}

	public void LoadMidCutscene(bool isStartedFromLevelSelection = false)
	{
		m_isCutsceneStartedFromLevelSelection = isStartedFromLevelSelection;
		Singleton<Loader>.Instance.LoadLevel(MidCutscene, GameState.Cutscene, true);
	}

	public void LoadEndingCutscene()
	{
		if (HasMidCutsceneEnabled())
		{
			LoadMidCutscene();
		}
		else
		{
			Singleton<Loader>.Instance.LoadLevel(EndingCutscene, GameState.Cutscene, true);
		}
	}

	public void LoadEpisodeSelection(bool showLoadingScreen)
	{
		Singleton<Loader>.Instance.LoadLevel(GameProgress.GetBool("legacy") ? "EpisodeSelectionLegacy" : "EpisodeSelection", GameState.EpisodeSelection, showLoadingScreen);
	}

	public void LoadCakeRaceMenu(bool showLoadingScreen = false)
	{
		Singleton<Loader>.Instance.LoadLevel("CakeRaceMenu", GameState.CakeRaceMenu, showLoadingScreen);
	}

	public void LoadLevelSelection(string episode, bool showLoadingScreen)
	{
		Singleton<Loader>.Instance.LoadLevel(episode, GameState.LevelSelection, showLoadingScreen);
	}

	public void LoadLevelSelectionAndLevel(string episode, int levelIndex)
	{
		m_openLevel = true;
		m_openLevelIndex = levelIndex;
		Singleton<Loader>.Instance.LoadLevel(episode, GameState.LevelSelection, true, false);
	}

	public void LoadCheatsPanel()
	{
		Singleton<Loader>.Instance.LoadLevel("CheatsPanel", GameState.CheatsPanel, true);
	}

	public bool CurrentStarLevelUnlocked()
	{
		int num = 0;
		int num2 = m_currentLevel / 5 * 5;
		if (m_levels.Count < 5)
		{
			return false;
		}
		for (int i = num2; i < num2 + 4; i++)
		{
			num += GameProgress.GetInt(m_levels[i].sceneName + "_stars");
		}
		return num >= m_starlevelLimits[(num2 + 4) / 5];
	}

	public bool CurrentEpisodeThreeStarred()
	{
		if (m_currentEpisodeType == EpisodeType.Normal)
		{
			bool flag = true;
			for (int i = 0; i < m_levels.Count; i++)
			{
				if (!flag)
				{
					break;
				}
				flag &= GameProgress.GetInt(m_levels[i].sceneName + "_stars") == 3;
			}
			return flag;
		}
		if (m_currentEpisodeType == EpisodeType.Race)
		{
			bool flag2 = true;
			for (int j = 0; j < gameData.m_raceLevels.Levels.Count; j++)
			{
				flag2 &= GameProgress.GetInt(gameData.m_raceLevels.Levels[j].SceneName + "_stars") == 3;
			}
			return flag2;
		}
		return false;
	}

	public bool CurrentEpisodeThreeStarredNormalLevels()
	{
		if (m_currentEpisodeType != EpisodeType.Normal)
		{
			return false;
		}
		if (!IsEpisodeCompletable())
		{
			return false;
		}
		bool flag = true;
		for (int i = 0; i < m_levels.Count; i++)
		{
			if (!flag)
			{
				break;
			}
			flag &= GameProgress.GetInt(m_levels[i].sceneName + "_stars") == 3;
		}
		return flag;
	}

	public bool CurrentEpisodeThreeStarredSpecialLevels()
	{
		if (m_currentEpisodeType != EpisodeType.Normal)
		{
			return false;
		}
		if (!IsEpisodeCompletable())
		{
			return false;
		}
		bool flag = true;
		for (int i = 4; i < m_levels.Count; i += 5)
		{
			if (!flag)
			{
				break;
			}
			flag &= GameProgress.GetInt(m_levels[i].sceneName + "_stars") == 3;
		}
		return flag;
	}

	private bool IsEpisodeCompletable()
	{
		return m_levels.Count == gameData.m_episodeLevels[CurrentEpisodeIndex].TotalLevelCount;
	}

	public EpisodeLevelInfo GetCurrentRowJokerLevel()
	{
		int num = m_currentLevel / 5 * 5;
		return (m_levels.Count < 5) ? null : m_levels[num + 4];
	}

	public int GetCurrentRowJokerLevelIndex()
	{
		int num = m_currentLevel / 5 * 5;
		return num + 4;
	}

	public void InitializeTestLevelState()
	{
		m_currentLevelName = SceneManager.GetActiveScene().name;
		LevelLoader[] array = UnityEngine.Object.FindObjectsByType<LevelLoader>();
		if (array.Length > 0)
		{
			m_currentLevelName = array[0].SceneName;
		}
		LevelManager[] array2 = UnityEngine.Object.FindObjectsByType<LevelManager>();
		if (array2.Length <= 0)
		{
			return;
		}
		m_gameState = GameState.Level;
		m_currentEpisodeType = EpisodeType.Normal;
		LevelManager levelManager = array2[0];
		if (levelManager.m_sandbox)
		{
			m_currentEpisodeType = EpisodeType.Sandbox;
		}
		else if (levelManager.m_raceLevel)
		{
			m_currentEpisodeType = EpisodeType.Race;
		}
		if (m_currentEpisodeType == EpisodeType.Sandbox)
		{
			foreach (SandboxLevels.LevelData level in gameData.m_sandboxLevels.Levels)
			{
				if (level.SceneName == m_currentLevelName)
				{
					m_currentSandboxIdentifier = level.m_identifier;
					break;
				}
			}
			return;
		}
		if (m_currentEpisodeType == EpisodeType.Race)
		{
			foreach (RaceLevels.LevelData level2 in gameData.m_raceLevels.Levels)
			{
				if (level2.SceneName == m_currentLevelName)
				{
					m_currentRaceLevelIdentifier = level2.m_identifier;
					break;
				}
			}
			return;
		}
		for (int i = 0; i < gameData.m_episodeLevels.Count; i++)
		{
			List<EpisodeLevelInfo> levelInfos = gameData.m_episodeLevels[i].LevelInfos;
			for (int j = 0; j < levelInfos.Count; j++)
			{
				if (levelInfos[j].sceneName == m_currentLevelName)
				{
					m_currentEpisodeIndex = i;
					m_currentEpisode = m_gameData.m_episodeLevels[m_currentEpisodeIndex].Name;
					m_currentLevel = j;
					break;
				}
			}
		}
	}

	private void Awake()
	{
		SetAsPersistant();
		if (Bundle.initialized)
		{
			gameData.commonAudioCollection.Initialize();
		}
		else
		{
			Bundle.AssetBundlesLoaded = (Action)Delegate.Combine(Bundle.AssetBundlesLoaded, (Action)delegate
			{
				gameData.commonAudioCollection.Initialize();
			});
		}
		if (Application.isEditor)
		{
			if (SceneManager.GetActiveScene().name == "MainMenu")
			{
				m_gameState = GameState.MainMenu;
			}
			else if (SceneManager.GetActiveScene().name == "EpisodeSelection" || SceneManager.GetActiveScene().name == "EpisodeSelectionLegacy")
			{
				m_gameState = GameState.EpisodeSelection;
			}
			else if (SceneManager.GetActiveScene().name == "SandboxLevelSelection")
			{
				m_gameState = GameState.SandboxLevelSelection;
			}
			else if (SceneManager.GetActiveScene().name == "RaceLevelSelection")
			{
				m_gameState = GameState.RaceLevelSelection;
			}
			else if (SceneManager.GetActiveScene().name == "KingPigFeed")
			{
				m_gameState = GameState.KingPigFeeding;
			}
			else if (SceneManager.GetActiveScene().name == "WorkShop")
			{
				m_gameState = GameState.WorkShop;
			}
			else if (SceneManager.GetActiveScene().name == "CakeRaceMenu")
			{
				m_gameState = GameState.CakeRaceMenu;
			}
			else
			{
				InitializeTestLevelState();
			}
		}
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	private void OnDestroy()
	{
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}

	private void OnApplicationFocus(bool focus)
	{
		Resources.UnloadUnusedAssets();
	}

	private IEnumerator Start()
	{
		while (!Bundle.initialized)
		{
			yield return null;
		}
		if (Application.isEditor)
		{
			EventManager.Send(new LoadLevelEvent(GameState.Undefined, m_gameState, string.Empty));
		}
	}

	public void Quit()
	{
		Application.Quit();
	}

	public void CreateMenuBackground()
	{
		string text = GameProgress.GetString("MenuBackground", string.Empty);
		GameObject gameObject = null;
		if (text != string.Empty)
		{
			gameObject = (GameObject)Resources.Load("Environment/Background/" + text, typeof(GameObject));
		}
		if (!gameObject)
		{
			gameObject = (GameObject)Resources.Load("Environment/Background/Background_Jungle_01_SET", typeof(GameObject));
		}
		UnityEngine.Object.Instantiate(gameObject, Vector3.forward * 10f, Quaternion.identity);
	}

	public string NextRaceLevel()
	{
		for (int i = 0; i < gameData.m_raceLevels.Levels.Count - 1; i++)
		{
			if (gameData.m_raceLevels.Levels[i].m_identifier == m_currentRaceLevelIdentifier)
			{
				return gameData.m_raceLevels.Levels[i + 1].m_identifier;
			}
		}
		return "UndefinedRaceLevel";
	}

	public string CurrentLevelLeaderboard()
	{
		RaceLevels.LevelData levelData = gameData.FindRaceLevel(m_currentRaceLevelIdentifier);
		if (levelData != null)
		{
			return levelData.m_leaderboardId;
		}
		return string.Empty;
	}

	public bool IsLastLevelInEpisode()
	{
		switch (m_currentEpisodeType)
		{
		case EpisodeType.Normal:
			return m_currentLevel == m_levels.Count - 2;
		case EpisodeType.Sandbox:
			return false;
		case EpisodeType.Race:
			return m_currentRaceLevelIdentifier == gameData.m_raceLevels.Levels[gameData.m_raceLevels.Levels.Count - 1].m_identifier;
		default:
			return false;
		}
	}

	public bool HasMidCutsceneEnabled()
	{
		return (CurrentEpisodeIndex == 4 || CurrentEpisodeIndex == 5) && m_currentLevel == 13;
	}

	public bool HasNextLevel()
	{
		switch (m_currentEpisodeType)
		{
		case EpisodeType.Normal:
			return (CurrentLevel + 1) % 5 != 0 && !IsNextPageComingSoon() && !IsLastLevelInEpisode();
		case EpisodeType.Sandbox:
			return false;
		case EpisodeType.Race:
			return !IsLastLevelInEpisode();
		default:
			return false;
		}
	}

	public bool HasCutScene()
	{
		switch (m_currentEpisodeType)
		{
		case EpisodeType.Normal:
			return (IsLastLevelInEpisode() && !string.IsNullOrEmpty(m_endingCutscene)) || (HasMidCutsceneEnabled() && !string.IsNullOrEmpty(m_midCutscene));
		case EpisodeType.Sandbox:
			return false;
		case EpisodeType.Race:
			return false;
		default:
			return false;
		}
	}
}
