using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelComplete : WPFMonoBehaviour
{
	private enum NextButtonState
	{
		NextLevelButton = 0,
		CutsceneButton = 1,
		UnlockNextLevelButton = 2,
		None = 3
	}

	private const string RACELEVEL_BUNDLE = "Episode_Race_Levels";

	[SerializeField]
	private GameObject m_starOne;

	[SerializeField]
	private GameObject m_starTwo;

	[SerializeField]
	private GameObject m_starThree;

	private GoalChallenge m_goal;

	private List<Challenge> m_challenges = new List<Challenge>();

	[SerializeField]
	private ObjectiveSlot m_objectiveOne;

	[SerializeField]
	private ObjectiveSlot m_objectiveTwo;

	[SerializeField]
	private ObjectiveSlot m_objectiveThree;

	[SerializeField]
	private GameObject m_controlsPanel;

	private Vector3 m_controlsPosition;

	[SerializeField]
	private GridLayout2 m_buttonGridLayout;

	private Vector3 m_hintHidePosition;

	private Vector3 m_hintPosition;

	private Vector3 m_controlsHidePosition;

	[SerializeField]
	private GameObject m_starPanel;

	private Vector3 m_starPanelPosition;

	private Vector3 m_starPanelHidePosition;

	[SerializeField]
	private GameObject m_background;

	private Vector3 m_backgroundPosition;

	private Vector3 m_backgroundHidePosition;

	private BasePart.PartType m_unlockedPart;

	private BasePart.PartType m_unlockedRaceLevelPart;

	private RaceLevels.LevelUnlockablePartsData m_raceLevelNumber;

	private bool m_sandboxUnlocked;

	[SerializeField]
	private GameObject m_episodeThreeStarStamp;

	private GameObject m_music;

	private bool m_jokerLevelUnlocked;

	[SerializeField]
	private GameObject[] episodeTitles;

	[SerializeField]
	private GameObject roadHogsTitle;

	private bool bShakeCamera;

	public GameObject homeButton;

	private float originalHomeButtonX;

	public GameObject controlsPanel;

	public GameObject rewardVideoButton;

	private float originalBackgroundScaleX;

	private bool hasTransformed;

	public GameObject pigFeedButton;

	public void SetGoal(GoalChallenge challenge)
	{
		m_goal = challenge;
	}

	public void SetChallenges(List<Challenge> challenges)
	{
		m_challenges = challenges;
	}

	public void OpenObjectiveTutorial(string slot)
	{
		int num = int.Parse(slot) - 2;
		if (num >= 0 && num <= 1)
		{
			WPFMonoBehaviour.levelManager.m_levelCompleteTutorialBookPagePrefab = m_challenges[num].m_tutorialBookPage;
			EventManager.Send(new UIEvent(UIEvent.Type.OpenTutorial));
		}
		else
		{
			WPFMonoBehaviour.levelManager.m_levelCompleteTutorialBookPagePrefab = m_goal.TutorialPage;
			EventManager.Send(new UIEvent(UIEvent.Type.OpenTutorial));
		}
	}

	private void OnEnable()
	{
		KeyListener.keyPressed += HandleKeyListenerkeyPressed;
		if ((bool)m_music)
		{
			m_music.GetComponent<AudioSource>().Play();
		}
	}

	private void OnDisable()
	{
		KeyListener.keyPressed -= HandleKeyListenerkeyPressed;
	}

	private void HandleKeyListenerkeyPressed(KeyCode obj)
	{
		if (obj == KeyCode.Escape)
		{
			EventManager.Send(new UIEvent(UIEvent.Type.LevelSelection));
		}
	}

	private void ReportLeaderboardScoreCallback(bool result)
	{
	}

	private IEnumerator Start()
	{
		bShakeCamera = false;
		m_objectiveOne.GetComponent<Collider>().enabled = false;
		m_objectiveTwo.GetComponent<Collider>().enabled = false;
		m_objectiveThree.GetComponent<Collider>().enabled = false;
		m_controlsPosition = m_controlsPanel.transform.position;
		m_controlsHidePosition = m_controlsPosition + new Vector3(0f, -5f, 0f);
		m_controlsPanel.transform.position = m_controlsHidePosition;
		m_starPanelPosition = m_starPanel.transform.position;
		m_starPanelHidePosition = m_starPanelPosition + new Vector3(0f, 12f, 0f);
		m_starPanel.transform.position = m_starPanelHidePosition;
		m_backgroundPosition = m_background.transform.position;
		m_backgroundHidePosition = m_backgroundPosition + new Vector3(0f, 12f, 0f);
		m_background.transform.position = m_backgroundHidePosition;
		GameObject bestTimeStamp = transform.Find("StarPanel/NewBestTimeStamp").gameObject;
		bestTimeStamp.SetActive(false);
		GameObject resultTime = transform.Find("StarPanel/ResultTime").gameObject;
		if (!WPFMonoBehaviour.levelManager || WPFMonoBehaviour.levelManager.m_raceLevel)
		{
			Transform transform2 = transform.Find("Rewards/Pig");
			transform2.Translate(0f, -1.4f, 0f);
			float num = ((!WPFMonoBehaviour.levelManager) ? 124.56f : WPFMonoBehaviour.levelManager.TimeElapsed);
			string text = RaceTimeCounter.FormatTime(num);
			resultTime.GetComponent<TextMesh>().text = text;
			resultTime.transform.Find("ResultTimeShadow").GetComponent<TextMesh>().text = text;
			if (GameProgress.HasBestTime(Singleton<GameManager>.Instance.CurrentSceneName))
			{
				float bestTime = GameProgress.GetBestTime(Singleton<GameManager>.Instance.CurrentSceneName);
				if (num < bestTime)
				{
					GameProgress.SetBestTime(Singleton<GameManager>.Instance.CurrentSceneName, num);
					bestTimeStamp.SetActive(true);
				}
			}
			else
			{
				GameProgress.SetBestTime(Singleton<GameManager>.Instance.CurrentSceneName, num);
				bestTimeStamp.SetActive(true);
			}
		}
		else
		{
			resultTime.GetComponent<Renderer>().enabled = false;
			resultTime.transform.Find("ResultTimeShadow").GetComponent<Renderer>().enabled = false;
		}
		m_starOne.SetActive(false);
		m_starTwo.SetActive(false);
		m_starThree.SetActive(false);
		if (m_challenges.Count >= 2 && m_challenges[1].IsCompleted() && !m_challenges[0].IsCompleted())
		{
			Challenge value = m_challenges[0];
			m_challenges[0] = m_challenges[1];
			m_challenges[1] = value;
		}
		float waitTime = 0.1f;
		while (!Mathf.Approximately(Time.timeScale, 1f) || waitTime > 0f)
		{
			waitTime -= Time.deltaTime;
			yield return null;
		}
		StartCoroutine(ShowStarPanel(1.5f));
		float firstStarTime = 2f;
		string currentScene = Singleton<GameManager>.Instance.CurrentSceneName;
		bool levelCompletedPreviously = GameProgress.IsLevelCompleted(currentScene);
		bool challenge1CompletedPreviously = GameProgress.IsChallengeCompleted(currentScene, m_challenges[0].ChallengeNumber);
		bool challenge2CompletedPreviously = GameProgress.IsChallengeCompleted(currentScene, m_challenges[1].ChallengeNumber);
		bool challenge1Completed = m_challenges.Count >= 1 && m_challenges[0].IsCompleted();
		bool challenge2Completed = m_challenges.Count >= 2 && m_challenges[1].IsCompleted();
		m_objectiveOne.SetChallenge(m_goal);
		GameProgress.SetChallengeCompleted(Singleton<GameManager>.Instance.CurrentSceneName, 0, true);
		if (m_challenges.Count >= 1)
		{
			m_objectiveTwo.SetChallenge(m_challenges[0]);
		}
		if (m_challenges.Count >= 2)
		{
			m_objectiveThree.SetChallenge(m_challenges[1]);
		}
		int totalStars = 0;
		if (levelCompletedPreviously)
		{
			totalStars++;
		}
		if (challenge1CompletedPreviously)
		{
			totalStars++;
		}
		if (challenge2CompletedPreviously)
		{
			totalStars++;
		}
		if (!levelCompletedPreviously)
		{
			totalStars++;
		}
		if (challenge1Completed && !challenge1CompletedPreviously)
		{
			totalStars++;
		}
		if (challenge2Completed && !challenge2CompletedPreviously)
		{
			totalStars++;
		}
		int starsInThisrun = 1;
		if (challenge1Completed)
		{
			starsInThisrun++;
		}
		if (challenge2Completed)
		{
			starsInThisrun++;
		}
		int starSoundIndex = totalStars - starsInThisrun;
		string previousStars = "0";
		string newStars = "0";
		int newStarsThisRun = 0;
		if (levelCompletedPreviously)
		{
			StartCoroutine(PlayOldStarEffects(m_objectiveOne, m_starOne, firstStarTime, true, WPFMonoBehaviour.gameData.commonAudioCollection.starEffects[starSoundIndex], "StarAppearing"));
			starSoundIndex++;
			previousStars = "1";
		}
		else
		{
			LevelCompletedForFirstTime();
			firstStarTime += 0.2f;
			StartCoroutine(PlayStarEffects(m_objectiveOne, m_starOne, null, firstStarTime, WPFMonoBehaviour.gameData.commonAudioCollection.starEffects[starSoundIndex], "StarAppearing"));
			starSoundIndex++;
			GameProgress.SetLevelCompleted(Singleton<GameManager>.Instance.CurrentSceneName);
			newStars = "1";
			newStarsThisRun++;
		}
		float secondStarTime = firstStarTime + 0.7f;
		if (challenge1CompletedPreviously)
		{
			AudioSource starAudio = null;
			if (challenge1Completed)
			{
				GameProgress.SetChallengeCompleted(Singleton<GameManager>.Instance.CurrentSceneName, m_challenges[0].ChallengeNumber, true);
				starAudio = WPFMonoBehaviour.gameData.commonAudioCollection.starEffects[starSoundIndex];
				starSoundIndex++;
			}
			StartCoroutine(PlayOldStarEffects(m_objectiveTwo, m_starTwo, secondStarTime, challenge1Completed, starAudio, "StarAppearing2"));
			previousStars += ",2";
		}
		else if (challenge1Completed)
		{
			GameProgress.SetChallengeCompleted(Singleton<GameManager>.Instance.CurrentSceneName, m_challenges[0].ChallengeNumber, true);
			StartCoroutine(PlayStarEffects(m_objectiveTwo, m_starTwo, m_challenges[0], secondStarTime, WPFMonoBehaviour.gameData.commonAudioCollection.starEffects[starSoundIndex], "StarAppearing2"));
			starSoundIndex++;
			newStars += ",2";
			newStarsThisRun++;
		}
		float thirdStarTime = secondStarTime + 0.7f;
		if (challenge2CompletedPreviously)
		{
			AudioSource starAudio2 = null;
			if (challenge2Completed)
			{
				GameProgress.SetChallengeCompleted(Singleton<GameManager>.Instance.CurrentSceneName, m_challenges[1].ChallengeNumber, true);
				starAudio2 = WPFMonoBehaviour.gameData.commonAudioCollection.starEffects[starSoundIndex];
				starSoundIndex++;
			}
			StartCoroutine(PlayOldStarEffects(m_objectiveThree, m_starThree, thirdStarTime, challenge2Completed, starAudio2, "StarAppearing3"));
			previousStars += ",3";
		}
		else if (challenge2Completed)
		{
			GameProgress.SetChallengeCompleted(Singleton<GameManager>.Instance.CurrentSceneName, m_challenges[1].ChallengeNumber, true);
			StartCoroutine(PlayStarEffects(m_objectiveThree, m_starThree, m_challenges[1], thirdStarTime, WPFMonoBehaviour.gameData.commonAudioCollection.starEffects[starSoundIndex], "StarAppearing3"));
			starSoundIndex++;
			newStars += ",3";
			newStarsThisRun++;
		}

		bool isJokerLevel = LevelInfo.IsStarLevel(Singleton<GameManager>.Instance.CurrentEpisodeIndex, Singleton<GameManager>.Instance.CurrentLevel);
		string sceneKey = Singleton<GameManager>.Instance.CurrentSceneName;
		bool wasRowThreeStarred = Singleton<GameManager>.Instance.CurrentStarLevelUnlocked();
		GameProgress.SetInt(Singleton<GameManager>.Instance.CurrentSceneName + "_stars", totalStars);
		bool isRowThreeStarred = Singleton<GameManager>.Instance.CurrentStarLevelUnlocked();
		m_jokerLevelUnlocked = isRowThreeStarred && !wasRowThreeStarred;
		StartCoroutine(StartMusic(thirdStarTime + 1f, WPFMonoBehaviour.gameData.commonAudioCollection.starLoops[totalStars - 1]));
		StartCoroutine(ShowBackground(1.5f, thirdStarTime - 1.5f));
		BasePart.PartType newRacePart = GetNewRacePart(newStarsThisRun);
		if (newRacePart != BasePart.PartType.Unknown)
		{
			m_unlockedRaceLevelPart = newRacePart;
		}
		if (!ShowRewards(ref thirdStarTime))
		{
			StartCoroutine(ShowLonelyPig(thirdStarTime + 1f, totalStars));
		}
		if (WPFMonoBehaviour.levelManager != null)
		{
			GameObject gameObject = GameObject.FindGameObjectWithTag("Goal");
			if (gameObject != null && gameObject.transform.Find("Dessert") != null)
			{
				string saveId = WPFMonoBehaviour.gameData.m_BonusDessert.GetComponent<Dessert>().saveId;
				GameProgress.AddDesserts(saveId, 1);
				WPFMonoBehaviour.levelManager.m_CollectedDessertsCount++;
			}
			if (WPFMonoBehaviour.levelManager.LevelDessertsCount > 0)
			{
				ShowDessertButton();
			}
		}
		StartCoroutine(CoroutineRunner.DelayActionSequence(delegate
		{
		}, thirdStarTime + 1.5f, false));
		StartCoroutine(ShowControls(thirdStarTime + 1.5f));
		StartCoroutine(ShowEpisodeThreeStarred(thirdStarTime + 2f));
		if ((challenge1Completed || challenge1CompletedPreviously) && m_challenges[0].Type == Challenge.ChallengeType.Time)
		{

		}
		else if ((challenge2Completed || challenge2CompletedPreviously) && m_challenges[1].Type == Challenge.ChallengeType.Time)
		{

		}
		else
		{
		}
		if ((bool)m_buttonGridLayout)
		{
			m_buttonGridLayout.UpdateLayout();
		}
	}

	private BasePart.PartType GetNewRacePart(int newStars)
	{
		int num = GameProgress.GetAllStars() + GameProgress.GetRaceLevelUnlockedStars();
		BasePart.PartType partType = BasePart.PartType.Unknown;
		int num2 = 0;
		string race_level_id = string.Empty;
		foreach (RaceLevels.LevelUnlockablePartsData levelUnlockable in WPFMonoBehaviour.gameData.m_raceLevels.LevelUnlockables)
		{
			if (!GameProgress.GetRaceLevelUnlocked(levelUnlockable.m_identifier))
			{
				continue;
			}
			for (int i = 0; i < levelUnlockable.m_tiers.Count; i++)
			{
				if (levelUnlockable.m_tiers[i].m_starLimit > num - newStars && levelUnlockable.m_tiers[i].m_starLimit <= num && levelUnlockable.m_tiers[i].m_starLimit > num2)
				{
					partType = levelUnlockable.m_tiers[i].m_part;
					num2 = levelUnlockable.m_tiers[i].m_starLimit;
					m_raceLevelNumber = levelUnlockable;
					race_level_id = levelUnlockable.m_identifier;
				}
			}
		}
		return partType;
	}

	private bool ShowRewards(ref float delay)
	{
		if (m_jokerLevelUnlocked)
		{
			string text = LevelSelector.DifferentiatedLevelLabel(Singleton<GameManager>.Instance.GetCurrentRowJokerLevelIndex());
			EpisodeLevelInfo currentRowJokerLevel = Singleton<GameManager>.Instance.GetCurrentRowJokerLevel();
			string empty = string.Empty;
			switch (Singleton<GameManager>.Instance.CurrentEpisodeIndex)
			{
			case 4:
				empty = "BonusLevelUnlockHalloween";
				break;
			case 5:
				empty = "BonusLevelUnlockGolden";
				break;
			default:
				empty = "BonusLevelUnlock";
				break;
			}
			Button component = transform.Find("Rewards").Find(empty).Find("Open")
				.Find("JokerLevelButton")
				.GetComponent<Button>();
			component.MethodToCall.SetMethod(gameObject.GetComponent<LevelComplete>(), "LoadJokerLevel", currentRowJokerLevel.sceneName);
			component.transform.Find("LevelNumber").GetComponent<TextMesh>().text = text;
			string currentLevelIdentifier = Singleton<GameManager>.Instance.CurrentLevelIdentifier;
			StartCoroutine(ShowUnlockedLevel(delay, empty));
		}
		else if (m_unlockedRaceLevelPart != BasePart.PartType.Unknown)
		{
			delay += 0.5f;
			StartCoroutine(ShowUnlockedRaceLevelPart(delay + 1f));
			delay += 0.5f;
		}
		else if (m_unlockedPart != BasePart.PartType.Unknown)
		{
			delay += 0.5f;
			StartCoroutine(ShowUnlockedPart(delay + 1f));
			delay += 0.5f;
		}
		else
		{
			if (!m_sandboxUnlocked)
			{
				return false;
			}
			Button component2 = transform.Find("Rewards/SandboxUnlock/Open/Sandbox").GetComponent<Button>();
			component2.MethodToCall.SetMethod(gameObject.GetComponent<LevelComplete>(), "LoadSandboxLevelSelection");
			StartCoroutine(ShowUnlockedSandbox(delay + 1f));
		}
		return true;
	}

	private void LevelCompletedForFirstTime()
	{
		if ((bool)WPFMonoBehaviour.levelManager)
		{
			foreach (LevelManager.PartCount item in WPFMonoBehaviour.levelManager.m_partsToUnlockOnCompletion)
			{
				GameProgress.AddSandboxParts(item.type, item.count);
				m_unlockedPart = item.type;
			}
			string sandboxToOpenForCurrentLevel = Singleton<GameManager>.Instance.SandboxToOpenForCurrentLevel;
			if (sandboxToOpenForCurrentLevel != string.Empty)
			{
				GameProgress.SetSandboxUnlocked(sandboxToOpenForCurrentLevel, true);
				GameProgress.UnlockButton("EpisodeButtonSandbox");
				m_sandboxUnlocked = true;
			}
			if (Singleton<GameManager>.Instance.CurrentEpisodeType == GameManager.EpisodeType.Race && Singleton<GameManager>.Instance.HasNextLevel())
			{
				GameProgress.SetRaceLevelUnlocked(Singleton<GameManager>.Instance.NextRaceLevel(), true);
			}
		}
	}

	private void SetNextLevelButtons()
	{
		if (m_controlsPanel == null)
		{
			return;
		}
		string[] names = Enum.GetNames(typeof(NextButtonState));
		Transform[] array = new Transform[names.Length];
		NextButtonState nextButtonState = NextButtonState.None;
		if (Singleton<GameManager>.Instance.HasCutScene())
		{
			nextButtonState = NextButtonState.CutsceneButton;
		}
		else if (Singleton<GameManager>.Instance.HasNextLevel())
		{
			nextButtonState = NextButtonState.NextLevelButton;
		}
		for (int i = 0; i < names.Length; i++)
		{
			Transform transform = (array[i] = m_controlsPanel.transform.Find("ButtonList/" + names[i]));
			if (transform != null)
			{
				transform.gameObject.SetActive(nextButtonState == (NextButtonState)i);
			}
		}
		if (nextButtonState == NextButtonState.NextLevelButton || nextButtonState != NextButtonState.CutsceneButton || !(array[(int)nextButtonState] != null))
		{
			return;
		}
		if (Singleton<GameManager>.Instance.LevelCount <= 15)
		{
			array[(int)nextButtonState].gameObject.SetActive(false);
			return;
		}
		if (Singleton<GameManager>.Instance.IsLastLevelInEpisode())
		{
			array[(int)nextButtonState].GetComponent<Button>().MethodToCall.SetMethod(this, "LoadEndingCutscene");
			if (false && GameProgress.GetInt(Singleton<GameManager>.Instance.CurrentSceneName + "_stars") != 3)
			{
				array[(int)nextButtonState].gameObject.SetActive(false);
				return;
			}
			GameProgress.SetInt(Singleton<GameManager>.Instance.EndingCutscene + "_played", 1);
		}
		else if (Singleton<GameManager>.Instance.HasMidCutsceneEnabled())
		{
			array[(int)nextButtonState].GetComponent<Button>().MethodToCall.SetMethod(this, "LoadMidCutscene");
			if (false && GameProgress.GetInt(Singleton<GameManager>.Instance.CurrentSceneName + "_stars") != 3)
			{
				array[(int)nextButtonState].gameObject.SetActive(false);
				return;
			}
			GameProgress.SetInt(Singleton<GameManager>.Instance.MidCutscene + "_played", 1);
		}
		array[(int)nextButtonState].position -= Vector3.forward * 8f;
	}

	private void ShowUnlockLevelRewardButton(Transform[] buttons)
	{
		buttons[2].localPosition -= Vector3.up * 4f;
		if (buttons[2] != null && WPFMonoBehaviour.gameData.m_unlockLevelAdButtonPrefab != null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(WPFMonoBehaviour.gameData.m_unlockLevelAdButtonPrefab);
			gameObject.transform.parent = buttons[2];
			gameObject.transform.localPosition = -Vector3.forward * 2f;
		}
	}

	private IEnumerator ShowUnlockedLevel(float delay, string rewardBonusLevelName)
	{
		yield return new WaitForSeconds(delay);
		Singleton<AudioManager>.Instance.Play2dEffect(WPFMonoBehaviour.gameData.commonAudioCollection.jokerLevelUnlocked);
		RewardView part = GameObject.Find("Rewards").transform.Find("UnlockPart").GetComponent<RewardView>();
		part.Hide();
		RewardView reward = GameObject.Find("Rewards").transform.Find(rewardBonusLevelName).GetComponent<RewardView>();
		if (reward.HasLocked())
		{
			reward.ShowLocked();
			GameObject.Find("Rewards").GetComponent<Animation>().Play("RewardAnimation");
			yield return new WaitForSeconds(0.75f);
		}
		reward.transform.FindChildRecursively("JokerLevelButton").transform.Find("Lock").GetComponent<Animation>().Play("LevelCompleteLockAnimation");
		yield return new WaitForSeconds(0.75f);
		ParticleSystem[] componentsInChildren = GameObject.Find(rewardBonusLevelName).transform.Find("Open").GetComponentsInChildren<ParticleSystem>();
		foreach (ParticleSystem particleSystem in componentsInChildren)
		{
			particleSystem.Play();
		}
		reward.ShowOpen();
		GameObject.Find("PigLevelCompleteBL").GetComponent<Animation>().wrapMode = WrapMode.Loop;
		GameObject.Find("PigLevelCompleteBL").GetComponent<Animation>().Play("PigLevelCompleteAnimation");
		GameObject.Find("Pig_ShadowBL").GetComponent<Animation>().wrapMode = WrapMode.Loop;
		GameObject.Find("Pig_ShadowBL").GetComponent<Animation>().Play("LevelCompleteShadowAnimation");
	}

	public void ResumeAnimations()
	{
		SetNextLevelButtons();
		int stars = GameProgress.GetInt(Singleton<GameManager>.Instance.CurrentSceneName + "_stars");
		if (!GameProgress.IsChallengeCompleted(Singleton<GameManager>.Instance.CurrentSceneName, m_challenges[0].ChallengeNumber))
		{
			m_starTwo.GetComponent<Renderer>().enabled = false;
		}
		if (!GameProgress.IsChallengeCompleted(Singleton<GameManager>.Instance.CurrentSceneName, m_challenges[1].ChallengeNumber))
		{
			m_starThree.GetComponent<Renderer>().enabled = false;
		}
		if (!m_jokerLevelUnlocked && m_unlockedPart == BasePart.PartType.Unknown && m_unlockedRaceLevelPart == BasePart.PartType.Unknown && !m_sandboxUnlocked)
		{
			StartCoroutine(ShowLonelyPig(0f, stars, false));
		}
	}

	private IEnumerator ShowLonelyPig(float delay, int stars, bool bPlayRewardAnim = true)
	{
		yield return new WaitForSeconds(delay);
		Transform lonePig = transform.Find("Rewards/Pig/LonePig");
		Transform lp1 = transform.Find("Rewards/Pig/LonePig/LonePig1Star");
		Transform lp2 = transform.Find("Rewards/Pig/LonePig/LonePig2Star");
		Transform lp3 = transform.Find("Rewards/Pig/LonePig/LonePig3Star");
		ParticleSystem[] ps = transform.Find("Rewards/Pig/LonelyPigParticles").GetComponentsInChildren<ParticleSystem>();
		lonePig.GetComponent<Renderer>().enabled = true;
		lp1.GetComponent<Renderer>().enabled = stars == 1;
		lp2.GetComponent<Renderer>().enabled = stars == 2;
		lp3.GetComponent<Renderer>().enabled = stars == 3;
		if (bPlayRewardAnim)
		{
			transform.Find("Rewards").GetComponent<Animation>().Play("RewardAnimation");
			yield return new WaitForSeconds(0.65f);
		}
		if (stars >= 2)
		{
			ParticleSystem[] array = ps;
			foreach (ParticleSystem particleSystem in array)
			{
				particleSystem.Play();
			}
		}
		yield return new WaitForSeconds(0.1f);
		switch (stars)
		{
		case 1:
			lp1.GetComponent<Animation>().Play("LevelCompleteLonePig1Star");
			yield break;
		case 2:
			lp2.GetComponent<Animation>().Play("LevelCompleteLonePig1Star");
			yield break;
		}
		lonePig.GetComponent<Animation>().Play("PigLevelCompleteAnimation");
		lp3.GetComponent<Animation>().Play("LevelCompleteLonePig1Star");
		yield return new WaitForSeconds(0.73f);
		while (true)
		{
			ParticleSystem[] array2 = ps;
			foreach (ParticleSystem particleSystem2 in array2)
			{
				particleSystem2.Play();
			}
			yield return new WaitForSeconds(0.7f);
		}
	}

	private void ShowDessertButton()
	{
        Transform transform = base.transform.FindChildRecursively("KingPigFeedButton");
		transform.gameObject.SetActive(WPFMonoBehaviour.levelManager.m_CollectedDessertsCount > 0);
		Transform transform2 = transform.Find("DessertReward");
		string text = "+" + WPFMonoBehaviour.levelManager.m_CollectedDessertsCount;
		transform2.Find("Icon/Text").GetComponent<TextMesh>().text = text;
		transform2.Find("Icon/Shadow").GetComponent<TextMesh>().text = text;
	}

	private IEnumerator ShowUnlockedSandbox(float delay)
	{
		yield return new WaitForSeconds(delay);
		Singleton<AudioManager>.Instance.Play2dEffect(WPFMonoBehaviour.gameData.commonAudioCollection.sandboxLevelUnlocked);
		RewardView part = GameObject.Find("Rewards").transform.Find("UnlockPart").GetComponent<RewardView>();
		part.Hide();
		RewardView reward = GameObject.Find("Rewards").transform.Find("SandboxUnlock").GetComponent<RewardView>();
		if (reward.HasLocked())
		{
			reward.ShowLocked();
			GameObject.Find("Rewards").GetComponent<Animation>().Play("RewardAnimation");
			yield return new WaitForSeconds(0.75f);
		}
		GameObject.Find("Sandbox").transform.Find("Lock").GetComponent<Animation>().Play("LevelCompleteLockAnimation");
		yield return new WaitForSeconds(0.6f);
		ParticleSystem[] componentsInChildren = GameObject.Find("SandboxUnlock").transform.Find("Open").GetComponentsInChildren<ParticleSystem>();
		foreach (ParticleSystem particleSystem in componentsInChildren)
		{
			particleSystem.Play();
		}
		reward.ShowOpen();
		GameObject.Find("PigLevelCompleteSB").GetComponent<Animation>().wrapMode = WrapMode.Loop;
		GameObject.Find("PigLevelCompleteSB").GetComponent<Animation>().Play("PigLevelCompleteAnimation");
		GameObject.Find("Pig_ShadowSB").GetComponent<Animation>().wrapMode = WrapMode.Loop;
		GameObject.Find("Pig_ShadowSB").GetComponent<Animation>().Play("LevelCompleteShadowAnimation");
	}

	private IEnumerator ShowUnlockedPart(float delay)
	{
		yield return new WaitForSeconds(delay);
		RewardView reward = GameObject.Find("Rewards").transform.Find("UnlockPart").GetComponent<RewardView>();
		reward.ShowOpen();
		reward.SetPart(m_unlockedPart);
		GameObject.Find("Rewards").GetComponent<Animation>().Play("RewardAnimation");
		GameObject.Find("PigLevelComplete").GetComponent<Animation>().wrapMode = WrapMode.Loop;
		GameObject.Find("PigLevelComplete").GetComponent<Animation>().Play("PigLevelCompleteAnimation");
		GameObject.Find("Pig_Shadow").GetComponent<Animation>().wrapMode = WrapMode.Loop;
		GameObject.Find("Pig_Shadow").GetComponent<Animation>().Play("LevelCompleteShadowAnimation");
	}

	private IEnumerator ShowUnlockedRaceLevelPart(float delay)
	{
		yield return new WaitForSeconds(delay);
		RewardView reward = GameObject.Find("Rewards").transform.Find("UnlockRaceLevelPart").GetComponent<RewardView>();
		reward.ShowOpen();
		reward.SetPart(m_unlockedRaceLevelPart);
		if (m_raceLevelNumber != null)
		{
			reward.transform.Find("Open/RaceLevelButton/LevelNumber").GetComponent<TextMesh>().text = m_raceLevelNumber.m_levelNumber;
			reward.transform.Find("Open/RaceLevelButton").GetComponent<Button>().MethodToCall.SetParameter(m_raceLevelNumber.m_identifier);
		}
		GameObject.Find("Rewards").GetComponent<Animation>().Play("RewardAnimation");
		GameObject.Find("PigLevelComplete").GetComponent<Animation>().wrapMode = WrapMode.Loop;
		GameObject.Find("PigLevelComplete").GetComponent<Animation>().Play("PigLevelCompleteAnimation");
		GameObject.Find("Pig_Shadow").GetComponent<Animation>().wrapMode = WrapMode.Loop;
		GameObject.Find("Pig_Shadow").GetComponent<Animation>().Play("LevelCompleteShadowAnimation");
	}

	private IEnumerator ShowStarPanel(float delay)
	{
		yield return new WaitForSeconds(delay);
		float t = 0f;
		while (t < 1f)
		{
			t = Mathf.Min(t + Time.deltaTime / 0.3f, 1f);
			m_starPanel.transform.position = Vector3.Slerp(m_starPanelHidePosition, m_starPanelPosition, t);
			yield return 0;
		}
	}

	private IEnumerator ShowBackground(float delay1, float delay2)
	{
		yield return new WaitForSeconds(delay1);
		if (!WPFMonoBehaviour.levelManager || WPFMonoBehaviour.levelManager.m_raceLevel)
		{
			m_backgroundPosition.y -= 1.6f;
		}
		float t = 0f;
		while (t < 1f)
		{
			t = Mathf.Min(t + Time.deltaTime / 0.3f, 1f);
			m_background.transform.position = Vector3.Slerp(m_backgroundHidePosition, m_backgroundPosition, t);
			yield return 0;
		}
		if (!WPFMonoBehaviour.levelManager || WPFMonoBehaviour.levelManager.m_raceLevel)
		{
			m_backgroundPosition.y += 1.6f;
		}
		yield return new WaitForSeconds(delay2);
		m_backgroundHidePosition = m_backgroundPosition;
		m_backgroundPosition.y -= 12.5f;
		t = 0f;
		while (t < 1f)
		{
			t = Mathf.Min(t + Time.deltaTime / 0.3f, 1f);
			m_background.transform.position = Vector3.Slerp(m_backgroundHidePosition, m_backgroundPosition, t);
			yield return 0;
		}
	}

	private IEnumerator ShowControls(float delay)
	{
		SetNextLevelButtons();
		yield return new WaitForSeconds(delay);
		float t = 0f;
		while (t < 1f)
		{
			t = Mathf.Min(t + Time.deltaTime / 0.25f, 1f);
			m_controlsPanel.transform.position = Vector3.Slerp(m_controlsHidePosition, m_controlsPosition, t);
			yield return 0;
		}
		m_objectiveOne.GetComponent<Collider>().enabled = true;
		m_objectiveTwo.GetComponent<Collider>().enabled = true;
		m_objectiveThree.GetComponent<Collider>().enabled = true;
	}

	private void UpdateScreenPlacements(GameObject target)
	{
		ScreenPlacement[] componentsInChildren = target.GetComponentsInChildren<ScreenPlacement>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.SetActive(false);
			componentsInChildren[i].gameObject.SetActive(true);
		}
	}

	private IEnumerator ShowEpisodeThreeStarred(float delay)
	{
		yield return new WaitForSeconds(delay);
		string episode = Singleton<GameManager>.Instance.CurrentEpisode;
		int episodeIndex = Singleton<GameManager>.Instance.CurrentEpisodeIndex;
		if (episode != string.Empty && Singleton<GameManager>.Instance.CurrentEpisodeThreeStarred() && !GameProgress.IsEpisodeThreeStarred(episode))
		{
			GameProgress.SetEpisodeThreeStarred(episode, true);
			m_episodeThreeStarStamp.GetComponent<Animation>().Play();
			GameObject gameObject = ((!(episode == "RaceLevelSelection")) ? UnityEngine.Object.Instantiate(episodeTitles[episodeIndex]) : UnityEngine.Object.Instantiate(roadHogsTitle));
			gameObject.transform.parent = m_episodeThreeStarStamp.transform;
			gameObject.transform.localPosition = new Vector3(0f, 0.345f, 0f);
			gameObject.transform.rotation = Quaternion.identity;
		}
	}

	private IEnumerator PlayStarEffects(ObjectiveSlot objective, GameObject star, Challenge challenge, float delay, AudioSource starAudio, string anim)
	{
		yield return new WaitForSeconds(delay);
		StartCoroutine(PlayStarEffects(objective, star, 0.25f, starAudio, anim));
	}

	private IEnumerator ShakeCamera(float power)
	{
		GameObject go = GameObject.Find("CameraSystem");
		bShakeCamera = true;
		Vector3 originalPos = go.transform.position;
		while (bShakeCamera)
		{
			Vector2 newPosition = UnityEngine.Random.insideUnitCircle * power;
			Vector3 pos = go.transform.position;
			go.transform.position = new Vector3(pos.x + newPosition.x * Time.deltaTime, pos.y + newPosition.y * Time.deltaTime, pos.z);
			yield return new WaitForEndOfFrame();
		}
		go.transform.position = originalPos;
	}

	private IEnumerator PlayStarEffects(ObjectiveSlot objective, GameObject star, float delay, AudioSource starAudio, string anim)
	{
		yield return new WaitForSeconds(delay);
		star.SetActive(true);
		star.GetComponent<Animation>().Play(anim);
		yield return new WaitForSeconds(0.5f);
		Singleton<AudioManager>.Instance.Play2dEffect(starAudio);
		StartCoroutine(ShakeCamera(16f));
		ParticleSystem[] componentsInChildren = star.GetComponentsInChildren<ParticleSystem>();
		foreach (ParticleSystem particleSystem in componentsInChildren)
		{
			particleSystem.Play();
		}
		yield return new WaitForSeconds(0.1f);
		objective.SetSucceeded();
		yield return new WaitForSeconds(0.2f);
		bShakeCamera = false;
	}

	private IEnumerator PlayOldStarEffects(ObjectiveSlot objective, GameObject star, float delay, bool completedInThisRun, AudioSource starAudio, string anim)
	{
		if (completedInThisRun)
		{
			yield return new WaitForSeconds(delay);
			star.SetActive(true);
			star.GetComponent<Animation>().Play(anim);
			yield return new WaitForSeconds(0.5f);
			if ((bool)starAudio)
			{
				Singleton<AudioManager>.Instance.Play2dEffect(starAudio);
			}
			StartCoroutine(ShakeCamera(16f));
			ParticleSystem[] componentsInChildren = star.GetComponentsInChildren<ParticleSystem>();
			foreach (ParticleSystem particleSystem in componentsInChildren)
			{
				particleSystem.Play();
			}
			yield return new WaitForSeconds(0.1f);
			objective.SetSucceeded();
			yield return new WaitForSeconds(0.2f);
			bShakeCamera = false;
		}
		else
		{
			star.SetActive(true);
		}
	}

	private IEnumerator StartMusic(float delay, AudioSource music)
	{
		yield return new WaitForSeconds(delay);
		WPFMonoBehaviour.levelManager.StopAmbient();
		m_music = Singleton<AudioManager>.Instance.SpawnLoopingEffect(music, transform);
	}

	public void LoadJokerLevel(string levelName)
	{
		Singleton<GameManager>.Instance.LoadStarLevelTransition(levelName);
	}

	public void LoadSandboxLevelSelection(string levelName)
	{
		Singleton<GameManager>.Instance.LoadSandboxLevelSelection();
	}

	public void LoadRaceLevel(string identifier)
	{
		if (Bundle.IsBundleLoaded(RACELEVEL_BUNDLE))
		{
			Singleton<GameManager>.Instance.LoadRaceLevelFromLevelCompleteMenu(identifier);
		}
		else
		{
			StartCoroutine(LoadRaceLevelDelayed(identifier));
		}
	}

	private IEnumerator LoadRaceLevelDelayed(string identifier)
	{
		if (!Bundle.IsBundleLoaded(RACELEVEL_BUNDLE))
		{
			Bundle.LoadBundleAsync(RACELEVEL_BUNDLE);
		}
		while (!Bundle.IsBundleLoaded(RACELEVEL_BUNDLE))
		{
			yield return null;
		}
		Singleton<GameManager>.Instance.LoadRaceLevelFromLevelCompleteMenu(identifier);
	}

	public void LoadEndingCutscene()
	{
		Singleton<GameManager>.Instance.LoadEndingCutscene();
	}

	public void LoadMidCutscene()
	{
		Singleton<GameManager>.Instance.LoadMidCutscene();
	}
}
