using System.Collections.Generic;
using UnityEngine;

public class KingPigFeedLevel : MonoBehaviour
{

	private void Awake()
	{
		if (GameTime.IsPaused())
		{
			GameTime.Pause(false);
		}
	}

	private void OnEnable()
	{
		KeyListener.keyReleased += HandleKeyReleased;
	}

	private void OnDisable()
	{
		KeyListener.keyReleased -= HandleKeyReleased;
	}

	public void GoBack()
	{
		KingPigFeedButton.LastDessertCount = KingPigFeedButton.CurrentDessertCount();
		if ((Singleton<GameManager>.Instance.GetPrevGameState() == GameManager.GameState.LevelSelection || Singleton<GameManager>.Instance.GetPrevGameState() == GameManager.GameState.Level) && Singleton<GameManager>.Instance.CurrentEpisode != string.Empty)
		{
			Singleton<GameManager>.Instance.LoadLevelSelection(Singleton<GameManager>.Instance.CurrentEpisode, true);
		}
		else
		{
			Singleton<GameManager>.Instance.LoadEpisodeSelection(true);
		}
	}

	private void OnDestroy()
	{
		if (GameTime.IsPaused())
		{
			GameTime.Pause(false);
		}
	}


	private void HandleKeyReleased(KeyCode obj)
	{
		bool flag = false;
		if (obj == KeyCode.Escape && !flag)
		{
			GoBack();
		}
	}

	public void ShowTutorialScreen()
	{
		GameObject original = Resources.Load("UI/TutorialPage", typeof(GameObject)) as GameObject;
		Object.Instantiate(original);
	}

}
