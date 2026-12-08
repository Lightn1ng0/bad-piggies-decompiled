using System;
using System.Collections.Generic;
using UnityEngine;

public class SandboxLevelButton : MonoBehaviour
{
	public string m_sandboxIdentifier;

	[SerializeField]
	private SandboxSelector m_sandboxSelector;

	[SerializeField]
	private TextMesh m_starsText;

	[SerializeField]
	public bool isBigSandboxButton;

	[SerializeField]
	private GameObject[] hideOnContentLocked;

	[SerializeField]
	private GameObject[] hideOnContentUnlocked;

	public int _page = 0;

	private Transform starSet;

	private GameObject episodeSelector;

	private Button setTooltipButton;

	private TextMesh[] priceLabels;

	private void OnEnable()
	{
		if (m_sandboxSelector != null && m_sandboxIdentifier.Equals("S-F") && GameProgress.GetSandboxUnlocked(m_sandboxIdentifier))
		{
			UnlockSandboxSequence component = GetComponent<UnlockSandboxSequence>();
			GameProgress.ButtonUnlockState buttonUnlockState = GameProgress.GetButtonUnlockState("SandboxLevelButton_" + m_sandboxIdentifier);
			if (component == null && buttonUnlockState == GameProgress.ButtonUnlockState.Locked)
			{
				gameObject.AddComponent<UnlockSandboxSequence>();
			}
			Button component2 = GetComponent<Button>();
			component2.MethodToCall.SetMethod(m_sandboxSelector, "LoadSandboxLevel", m_sandboxIdentifier);
			string text = WPFMonoBehaviour.gameData.m_sandboxLevels.GetLevelData(m_sandboxIdentifier).m_starBoxCount.ToString();
			m_starsText.text = GameProgress.SandboxStarCount(m_sandboxSelector.FindLevelFile(m_sandboxIdentifier)) + "/" + text;
			for (int i = 0; i < hideOnContentUnlocked.Length; i++)
			{
				hideOnContentUnlocked[i].SetActive(false);
			}
			for (int j = 0; j < hideOnContentLocked.Length; j++)
			{
				hideOnContentLocked[j].SetActive(true);
			}
		}
	}

	private void Start()
	{
		if (isBigSandboxButton && transform.parent != null)
		{
			m_sandboxSelector = transform.parent.GetComponent<SandboxSelector>();
		}
		if (m_sandboxSelector == null && transform.parent != null && transform.parent.parent != null)
		{
			m_sandboxSelector = transform.parent.parent.GetComponent<SandboxSelector>();
		}
		starSet = transform.Find("StarSet");
		if (starSet != null && !isBigSandboxButton)
		{
			starSet.parent = transform.parent;
		}
		UnlockSandboxSequence component = GetComponent<UnlockSandboxSequence>();
		bool flag = GameProgress.GetSandboxUnlocked(m_sandboxIdentifier);
		bool isOdyssey = false;
		if (isOdyssey && (m_sandboxIdentifier.Equals("S-M") || m_sandboxIdentifier.Equals("S-F")))
		{
			flag = true;
		}
		if (!flag && m_sandboxIdentifier.Equals("S-M"))
		{

		}
		else if (!flag && m_sandboxIdentifier.Equals("S-F"))
		{
			
		}
		else if (!flag && !isOdyssey)
		{

		}
		else if (!flag && isOdyssey)
		{
			TooltipInfo component2 = GetComponent<TooltipInfo>();
			if (component2 != null)
			{
				setTooltipButton = GetComponent<Button>();
				setTooltipButton.MethodToCall.SetMethod(component2, "Show");
			}
		}
		GameProgress.ButtonUnlockState buttonUnlockState = GameProgress.GetButtonUnlockState("SandboxLevelButton_" + m_sandboxIdentifier);
		if (flag)
		{
			if (component == null && buttonUnlockState == GameProgress.ButtonUnlockState.Locked)
			{
				gameObject.AddComponent<UnlockSandboxSequence>();
			}
			Button component3 = GetComponent<Button>();
			component3.MethodToCall.SetMethod(m_sandboxSelector, "LoadSandboxLevel", m_sandboxIdentifier);
			string text = WPFMonoBehaviour.gameData.m_sandboxLevels.GetLevelData(m_sandboxIdentifier).m_starBoxCount.ToString();
			m_starsText.text = GameProgress.SandboxStarCount(m_sandboxSelector.FindLevelFile(m_sandboxIdentifier)) + "/" + text;
			for (int num = 0; num < hideOnContentUnlocked.Length; num++)
			{
				hideOnContentUnlocked[num].SetActive(false);
			}
		}
		else if (!flag && m_starsText != null)
		{
			string arg = WPFMonoBehaviour.gameData.m_sandboxLevels.GetLevelData(m_sandboxIdentifier).m_starBoxCount.ToString();
			m_starsText.text = string.Format("{0}/{1}", 0, arg);
			for (int num2 = 0; num2 < hideOnContentLocked.Length; num2++)
			{
				hideOnContentLocked[num2].SetActive(false);
			}
		}
	}

	private void Update()
	{
		if (setTooltipButton != null)
		{
			setTooltipButton.Lock(false);
		}
	}
}
