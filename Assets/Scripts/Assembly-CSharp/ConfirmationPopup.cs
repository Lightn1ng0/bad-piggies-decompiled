using System;
using UnityEngine;

public class ConfirmationPopup : MonoBehaviour
{
	public event Action PopupClosed;

	public void DismissDialog()
	{
		gameObject.SetActive(false);
		PopupClosed?.Invoke();
	}

	public void ExitGame()
	{
		Application.Quit();
	}
}
