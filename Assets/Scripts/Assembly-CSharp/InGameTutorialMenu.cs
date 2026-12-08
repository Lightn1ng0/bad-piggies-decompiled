using UnityEngine;

public class InGameTutorialMenu : WPFMonoBehaviour
{
	public GameObject m_tutorialBookPrefab;

	[SerializeField]
	private GameObject m_cakeRaceTutorialBookPrefab;

	private GameObject m_tutorialBook;

	private void OnEnable()
	{
		Resources.UnloadUnusedAssets();

		m_tutorialBook = Object.Instantiate(m_tutorialBookPrefab);
		m_tutorialBook.transform.parent = base.transform;
	}

	private void OnDisable()
	{
		Object.Destroy(m_tutorialBook);
		if (WPFMonoBehaviour.levelManager.m_showPowerupTutorial)
		{
			WPFMonoBehaviour.levelManager.m_showPowerupTutorial = false;
			GameProgress.SetBool("PowerupTutorialShown", true);
		}
		Resources.UnloadUnusedAssets();
	}
}
