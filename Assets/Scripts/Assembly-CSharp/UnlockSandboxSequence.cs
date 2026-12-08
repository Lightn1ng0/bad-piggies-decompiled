using System.Collections;
using UnityEngine;

public class UnlockSandboxSequence : MonoBehaviour
{
	public CompactEpisodeSelector episodeSelector;
	public PageSelector pageSelector;

	private SandboxSkullLevelButton sandboxSkullLevelButton;

	private ButtonLock buttonLock;

	private string buttonUnlockKey = string.Empty;

	private int targetPage = -1;
	private bool isWaitingForPage;
	private Coroutine pageUnlockCoroutine;

	private void Awake()
	{
		episodeSelector = CompactEpisodeSelector.Instance;
		pageSelector = GetComponentInParent<PageSelector>();
		if (buttonLock == null)
		{
			buttonLock = GetComponentInChildren<ButtonLock>();
		}

		SandboxLevelButton component = GetComponent<SandboxLevelButton>();
		if (component != null)
		{
			targetPage = component._page;
			if (!GameProgress.GetSandboxUnlocked(component.m_sandboxIdentifier))
			{
				GameProgress.SetSandboxUnlocked(component.m_sandboxIdentifier, true);
			}
			buttonUnlockKey = string.Format("SandboxLevelButton_{0}", component.m_sandboxIdentifier);
			if (GameProgress.GetFullVersionUnlocked() || GameProgress.GetSandboxUnlocked(component.m_sandboxIdentifier) || (component.m_sandboxIdentifier.Equals("S-F") && GameProgress.GetSandboxUnlocked("S-F")))
			{
				if (GameProgress.GetButtonUnlockState(buttonUnlockKey) == GameProgress.ButtonUnlockState.Locked)
				{
					TriggerUnlock();
				}
				return;
			}
			GameProgress.SetButtonUnlockState(buttonUnlockKey, GameProgress.ButtonUnlockState.Locked);
			Transform StarSet = transform.Find("StarSet");
			if (StarSet != null)
			{
				StarSet.gameObject.SetActive(false);
			}
			return;
		}

		SandboxSkullLevelButton component2 = GetComponent<SandboxSkullLevelButton>();
		if (component2 != null)
		{
			targetPage = component2._page;
			if (!GameProgress.GetSandboxUnlocked(component2.m_sandboxIdentifier))
			{
				GameProgress.SetSandboxUnlocked(component2.m_sandboxIdentifier, true);
			}
			buttonUnlockKey = string.Format("SandboxLevelButton_{0}", component2.m_sandboxIdentifier);
			if (!GameProgress.GetFullVersionUnlocked() && !GameProgress.GetSandboxUnlocked(component2.m_sandboxIdentifier))
			{
				return;
			}
			if (GameProgress.GetButtonUnlockState(buttonUnlockKey) == GameProgress.ButtonUnlockState.Locked)
			{
				TriggerUnlock();
				return;
			}
			GameProgress.SetButtonUnlockState(buttonUnlockKey, GameProgress.ButtonUnlockState.Locked);
			Transform transform2 = transform.Find("StarSet");
			if (transform2 != null)
			{
				transform2.gameObject.SetActive(false);
			}
		}

		SandboxLevelSpecialButton component3 = GetComponent<SandboxLevelSpecialButton>();
		if (component3 != null)
		{
			targetPage = component3._page;
			if (!GameProgress.GetSandboxUnlocked(component3.m_sandboxIdentifier))
			{
				GameProgress.SetSandboxUnlocked(component3.m_sandboxIdentifier, true);
			}
			buttonUnlockKey = string.Format("SandboxLevelButton_{0}", component3.m_sandboxIdentifier);
			if (!GameProgress.GetFullVersionUnlocked() && !GameProgress.GetSandboxUnlocked(component3.m_sandboxIdentifier))
			{
				return;
			}
			if (GameProgress.GetButtonUnlockState(buttonUnlockKey) == GameProgress.ButtonUnlockState.Locked)
			{
				TriggerUnlock();
				return;
			}
			GameProgress.SetButtonUnlockState(buttonUnlockKey, GameProgress.ButtonUnlockState.Locked);
			Transform transform3 = transform.Find("StarSet");
			if (transform3 != null)
			{
				transform3.gameObject.SetActive(false);
			}
		}
	}

	private void OnDestroy()
	{
		UnsubscribeFromPageSelector();
	}

	private void TriggerUnlock()
	{
		if (episodeSelector != null)
		{
			episodeSelector.StartCoroutine(UnlockSequence());
			return;
		}

		if (pageSelector == null || targetPage < 0 || pageSelector.Page == targetPage)
		{
			StartUnlockSequence2Once();
			return;
		}

		if (!isWaitingForPage)
		{
			isWaitingForPage = true;
			pageSelector.PageChanged += HandlePageChanged;
		}
	}

	private void HandlePageChanged(int newPage)
	{
		if (!isWaitingForPage || newPage != targetPage)
		{
			return;
		}

		UnsubscribeFromPageSelector();
		StartUnlockSequence2Once();
	}

	private void UnsubscribeFromPageSelector()
	{
		if (isWaitingForPage && pageSelector != null)
		{
			pageSelector.PageChanged -= HandlePageChanged;
		}
		isWaitingForPage = false;
	}

	private void StartUnlockSequence2Once()
	{
		if (pageUnlockCoroutine == null)
		{
			pageUnlockCoroutine = StartCoroutine(UnlockSequence2());
		}
	}

	private IEnumerator UnlockSequence()
	{
		while (!episodeSelector.IsRotated)
		{
			yield return null;
		}
		if ((bool)GetComponent<EpisodeButton>())
		{
			episodeSelector.MoveToTarget(transform);
		}
		else
		{
			episodeSelector.MoveToTarget(transform.parent);
		}
		yield return new WaitForSeconds(0.5f);
		while (!episodeSelector.IsRotated)
		{
			yield return null;
		}
		GameProgress.UnlockButton(buttonUnlockKey);
		if (buttonLock != null)
		{
			buttonLock.NotifyUnlocked();
		}
	}

	private IEnumerator UnlockSequence2()
	{
		yield return new WaitForSeconds(0.5f);
		GameProgress.UnlockButton(buttonUnlockKey);
		if (buttonLock != null)
		{
			buttonLock.NotifyUnlocked();
		}
	}
}