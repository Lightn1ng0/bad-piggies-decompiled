using System;
using System.Collections.Generic;
using UnityEngine;

public class SandboxSkullLevelButton : MonoBehaviour
{
	[SerializeField]
	private CollectableType collectableType;

	public string m_sandboxIdentifier;

	[SerializeField]
	private SandboxSelector m_sandboxSelector;

	[SerializeField]
	private TextMesh m_starsText;

	[SerializeField]
	private TextMesh m_Text;

	[SerializeField]
	private int m_Limit;

	public int _page = 0;


	private Transform starSet;

	private Transform collectSet;

	private void Start()
	{
		if (transform.parent != null && m_sandboxSelector == null)
		{
			m_sandboxSelector = transform.parent.GetComponent<SandboxSelector>();
		}
		starSet = transform.Find("StarSet");
		collectSet = transform.Find("Set");
		m_Limit = 10;
		bool flag = false;
		switch (collectableType)
		{
		case CollectableType.Skull:
			flag = GameProgress.SecretSkullCount() >= m_Limit || GameProgress.GetSandboxUnlocked(m_sandboxIdentifier);
			break;
		case CollectableType.Statue:
			flag = GameProgress.SecretStatueCount() >= m_Limit || GameProgress.GetSandboxUnlocked(m_sandboxIdentifier);
			break;
		}
		GameProgress.ButtonUnlockState buttonUnlockState = GameProgress.GetButtonUnlockState("SandboxLevelButton_" + m_sandboxIdentifier);
		if (flag && buttonUnlockState == GameProgress.ButtonUnlockState.Locked && GetComponent<UnlockSandboxSequence>() == null)
		{
			gameObject.AddComponent<UnlockSandboxSequence>();
		}
		if (flag)
		{
			Button component = GetComponent<Button>();
			component.MethodToCall.SetMethod(m_sandboxSelector.gameObject.GetComponent<SandboxSelector>(), "LoadSandboxLevel", m_sandboxIdentifier);
			if (collectSet != null)
			{
				collectSet.gameObject.SetActive(false);
			}
			if (starSet != null)
			{
				starSet.gameObject.SetActive(true);
			}
			string text = WPFMonoBehaviour.gameData.m_sandboxLevels.GetLevelData(m_sandboxIdentifier).m_starBoxCount.ToString();
			m_starsText.text = GameProgress.SandboxStarCount(m_sandboxSelector.FindLevelFile(m_sandboxIdentifier)) + "/" + text;
			return;
		}
		if (starSet != null)
		{
			starSet.gameObject.SetActive(false);
		}
		int num = 0;
		switch (collectableType)
		{
		case CollectableType.Skull:
			num = GameProgress.SecretSkullCount();
			break;
		case CollectableType.Statue:
			num = GameProgress.SecretStatueCount();
			break;
		}
		m_Text.text = string.Format("{0}/{1}", num, m_Limit);
		m_Text.SendMessage("TextUpdated", SendMessageOptions.DontRequireReceiver);
	}
}
