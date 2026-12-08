using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaceLevelButton : MonoBehaviour
{
	public string m_raceLevelIdentifier;

	public int m_levelNumber;

	[SerializeField]
	private RaceLevelSelector m_raceLevelSelector;

	[SerializeField]
	private TextMesh m_starsText;

	[SerializeField]
	private AnimationClip shake;

	private void Start()
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = GameProgress.GetRaceLevelUnlocked(m_raceLevelIdentifier) || GameProgress.AllLevelsUnlocked();
		bool flag4 = false;
		bool flag5 = false;
		int levelIndex = m_raceLevelSelector.m_raceLevels.GetLevelIndex(m_raceLevelIdentifier);
		if (levelIndex > 0)
		{
			RaceLevels.LevelData levelData = m_raceLevelSelector.m_raceLevels.Levels[levelIndex - 1];
			int num = GameProgress.GetInt(levelData.SceneName + "_stars");
			if (GameProgress.GetRaceLevelUnlocked(levelData.m_identifier) && num > 0)
			{
				flag = true;
			}
			if (GameProgress.GetRaceLevelUnlocked(levelData.m_identifier) || GameProgress.AllLevelsUnlocked())
			{
				flag2 = true;
			}
		}
		if (!false && flag2 && !flag3)
		{
			int cost = 1;
			AddRoadHogsUnlockDialog(GetComponent<Button>(), m_raceLevelIdentifier, cost, () => int.MaxValue >= cost);
		}
		else if (!flag3)
		{
			Animation animation = gameObject.AddComponent<Animation>();
			animation.AddClip(shake, shake.name);
			ButtonAnimation buttonAnimation = gameObject.AddComponent<ButtonAnimation>();
			buttonAnimation.PlayWholeAnimation = true;
			buttonAnimation.ActivateAnimationName = shake.name;
			gameObject.AddComponent<InactiveButton>();
		}
		if (!flag4 && flag && !flag3)
		{
			GameProgress.SetRaceLevelUnlocked(m_raceLevelIdentifier, true);
		}
		if (flag4 && (flag || flag2 || flag5))
		{
			flag4 = false;
		}
		GameProgress.ButtonUnlockState buttonUnlockState = GameProgress.GetButtonUnlockState("RaceLevelButton_" + m_raceLevelIdentifier);
		if (flag3 && buttonUnlockState == GameProgress.ButtonUnlockState.Locked && !flag4)
		{
			StartCoroutine(UnlockNowSequence());
		}
		if ((flag3 && !flag4) || !transform.Find("Lock"))
		{
			Button component = GetComponent<Button>();
			component.MethodToCall.SetMethod(m_raceLevelSelector.gameObject.GetComponent<RaceLevelSelector>(), "LoadRaceLevel", m_raceLevelIdentifier);
			string sceneName = WPFMonoBehaviour.gameData.FindRaceLevel(m_raceLevelIdentifier).SceneName;
			int num2 = GameProgress.GetInt(m_raceLevelSelector.FindLevelFile(m_raceLevelIdentifier) + "_stars");
			bool flag6 = true;
			bool flag7 = true;
			bool flag8 = true;
			GameObject[] array = new GameObject[6]
			{
				component.transform.Find("StarSet/Star1").gameObject,
				component.transform.Find("StarSet/Star2").gameObject,
				component.transform.Find("StarSet/Star3").gameObject,
				component.transform.Find("CoinSet/Star1").gameObject,
				component.transform.Find("CoinSet/Star2").gameObject,
				component.transform.Find("CoinSet/Star3").gameObject
			};
			int num3 = 0;
			if (flag6)
			{
				num3++;
			}
			if (flag7)
			{
				num3++;
			}
			if (flag8)
			{
				num3++;
			}
			for (int num4 = 0; num4 < 3; num4++)
			{
				bool flag9 = num4 + 1 <= num2;
				bool flag10 = num4 + 1 <= num3 || false;
				array[num4].SetActive(flag9 && !flag10);
				array[num4 + 3].SetActive(flag9 && flag10);
			}
			string sceneName2 = m_raceLevelSelector.m_raceLevels.GetLevelData(m_raceLevelIdentifier).SceneName;
			if (GameProgress.HasBestTime(sceneName2))
			{
				float num5 = Mathf.Clamp(GameProgress.GetBestTime(sceneName2), 0f, 3599.99f);
				TimeSpan timeSpan = TimeSpan.FromSeconds(num5);
				transform.Find("BestTime").GetComponent<TextMesh>().text = string.Format("{0:D2}:{1:D2}.{2:D2}", timeSpan.Minutes, timeSpan.Seconds, timeSpan.Milliseconds / 10);
				transform.Find("BestTime").gameObject.SetActive(true);
				transform.Find("TimeBG").gameObject.SetActive(true);
			}
		}
		else
		{
			transform.Find("StarSet").gameObject.SetActive(false);
			transform.Find("CoinSet").gameObject.SetActive(false);
			transform.Find("BestTime").gameObject.SetActive(false);
			transform.Find("TimeBG").gameObject.SetActive(false);
		}
	}

	private void AddRoadHogsUnlockDialog(Button button, string levelIdentifier, int price, Func<bool> requirements)
	{
		GameData gameData = Singleton<GameManager>.Instance.gameData;
		if (!(gameData.m_roadHogsUnlockDialog != null) || !(gameData.m_genericButtonPrefab != null))
		{
			return;
		}
		GameObject gameObject = transform.Find("Finger").gameObject;
		gameObject.GetComponent<Renderer>().enabled = true;
		GameObject gameObject2 = UnityEngine.Object.Instantiate(gameData.m_roadHogsUnlockDialog);
		gameObject2.transform.position = new Vector3(0f, 0f, -15f);
		GameObject gameObject3 = UnityEngine.Object.Instantiate(gameData.m_genericButtonPrefab);
		gameObject3.transform.parent = transform;
		gameObject3.transform.localPosition = Vector3.zero + new Vector3(0f, 0f, -1f);
		gameObject3.transform.localRotation = Quaternion.identity;
		gameObject3.GetComponent<BoxCollider>().size = gameObject.GetComponent<BoxCollider>().size;
		TextDialog dialog = gameObject2.GetComponent<TextDialog>();
		button.MethodToCall.SetMethod(dialog, "Open");
		gameObject3.GetComponent<Button>().MethodToCall.SetMethod(dialog, "Open");
		dialog.ConfirmButtonText = string.Format("[snout] {0}", price);
		dialog.ShowConfirmEnabled = () => true;
		dialog.Close();
		dialog.SetOnConfirm(delegate
		{
			if (!GameProgress.GetRaceLevelUnlocked(levelIdentifier) && requirements())
			{
				GameProgress.SetRaceLevelUnlocked(levelIdentifier, true);
				GameProgress.SetButtonUnlockState("RaceLevelButton_" + levelIdentifier, GameProgress.ButtonUnlockState.Locked);
				Singleton<GameManager>.Instance.ReloadCurrentLevel(true);
				Dictionary<string, string> data = new Dictionary<string, string>
				{
					{ "Item_name", "Snout Coin" },
					{ "Type_of_item", "currency" },
					{
						"Amount",
						string.Format("{0}", price)
					},
					{
						"Type_of_use",
						string.Format("Unlock {0} Race Level", levelIdentifier)
					},
					{ "Screen", "Episode Race Level Selection" },
					{ "Level", "None" }
				};
				EventManager.Connect<LevelLoadedEvent>(DelayedPurchaseSound);
			}
			else if (!requirements())
			{
				dialog.Close();
			}
			else
			{
				dialog.Close();
			}
		});
	}

	private void DelayedPurchaseSound(LevelLoadedEvent data)
	{
		EventManager.Disconnect<LevelLoadedEvent>(DelayedPurchaseSound);
		Singleton<AudioManager>.Instance.Spawn2dOneShotEffect(WPFMonoBehaviour.gameData.commonAudioCollection.snoutCoinUse);
	}

	private IEnumerator UnlockNowSequence()
	{
		yield return null;
		GameProgress.UnlockButton("RaceLevelButton_" + m_raceLevelIdentifier);
		transform.Find("Lock").GetComponent<ButtonLock>().NotifyUnlocked();
	}
}
