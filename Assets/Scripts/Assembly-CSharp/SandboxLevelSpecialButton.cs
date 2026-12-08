using UnityEngine;

public class SandboxLevelSpecialButton : MonoBehaviour
{
	[SerializeField]
	public string m_sandboxIdentifier;

	[SerializeField]
	private SandboxSelector m_sandboxSelector;

	[SerializeField]
	private TextMesh m_starsText;

	public int _page = 0;


	private Transform starSet;

	private void Start()
	{
		starSet = transform.Find("StarSet");
		if (starSet != null)
		{
			starSet.parent = transform.parent;
		}
		GameProgress.ButtonUnlockState buttonUnlockState = GameProgress.GetButtonUnlockState("SandboxLevelButton_" + m_sandboxIdentifier);
		if (buttonUnlockState == GameProgress.ButtonUnlockState.Locked && GetComponent<UnlockSandboxSequence>() == null)
		{
			gameObject.AddComponent<UnlockSandboxSequence>();
		}
		ShowUnlocked();
	}

	private void ShowUnlocked()
	{
		Button component = GetComponent<Button>();
		component.MethodToCall.SetMethod(m_sandboxSelector.gameObject.GetComponent<SandboxSelector>(), "LoadSandboxLevel", m_sandboxIdentifier);
		string text = WPFMonoBehaviour.gameData.m_sandboxLevels.GetLevelData(m_sandboxIdentifier).m_starBoxCount.ToString();
		m_starsText.text = GameProgress.SandboxStarCount(m_sandboxSelector.FindLevelFile(m_sandboxIdentifier)) + "/" + text;
	}
}
