using System;
using UnityEngine;

public class VisibilityToggle : MonoBehaviour
{
	[SerializeField]
	private string gameConfigTitle = string.Empty;

	[SerializeField]
	private string gameConfigKey = string.Empty;

	[SerializeField]
	private bool isEnabledAtStart = true;

	private void Awake()
	{
		Enable(isEnabledAtStart);
	}

	private void Enable(bool enable)
	{
		UnityEngine.Debug.LogWarning("VisibilityToggle: " + enable);
		gameObject.SetActive(enable);
	}
}
