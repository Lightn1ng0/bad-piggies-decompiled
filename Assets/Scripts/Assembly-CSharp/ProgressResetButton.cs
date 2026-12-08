using System;
using UnityEngine;

public class ProgressResetButton : MonoBehaviour
{
	#region Layout Constants
	private const float RefWidth = 1920f;

	private const float RefHeight = 1080f;

	private const float RefX = 10f;

	private const float RefY = 100f;

	private const float RefButtonWidth = 120f;

	private const float RefButtonHeight = 100f;

	private const float RefFontSize = 15f;
	#endregion

	#region State & Style
	private int lastScreenWidth = -1;

	private int lastScreenHeight = -1;

	private Rect lastHudRect = new Rect(-1f, -1f, -1f, -1f);

	private Rect buttonRect;

	private int fontSize = 15;

	private GUIStyle buttonStyle;

	private bool isCheatsEnabled;
	#endregion

	#region Cheats Visibility
#if !UNITY_EDITOR
	private static bool HasCommandLineArgument(string targetArg)
	{
		string[] args = Environment.GetCommandLineArgs();
		for (int i = 1; i < args.Length; i++)
		{
			if (string.Equals(args[i], targetArg, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}
#endif

	private void Awake()
	{
#if UNITY_EDITOR
		isCheatsEnabled = true;
#else
		isCheatsEnabled = HasCommandLineArgument("-cheats");
#endif
		gameObject.SetActive(isCheatsEnabled);
	}
	#endregion

	#region HUD Scaling & OnGUI
	private Camera FindHudCamera()
	{
		try
		{
			GameObject hudObject = GameObject.FindWithTag("HUDCamera");
			if (hudObject != null)
			{
				Camera cam = hudObject.GetComponent<Camera>();
				if (cam != null)
				{
					return cam;
				}
			}
		}
		catch (UnityException)
		{
		}

		Camera[] cameras = Camera.allCameras;
		for (int i = 0; i < cameras.Length; i++)
		{
			if (cameras[i] != null && cameras[i].CompareTag("HUDCamera"))
			{
				return cameras[i];
			}
		}
		return null;
	}

	private static bool RectsApproximatelyEqual(Rect a, Rect b)
	{
		return Mathf.Approximately(a.x, b.x)
			&& Mathf.Approximately(a.y, b.y)
			&& Mathf.Approximately(a.width, b.width)
			&& Mathf.Approximately(a.height, b.height);
	}

	private void Recalculate(Camera hudCamera, Rect hudRect)
	{
		lastScreenWidth = Screen.width;
		lastScreenHeight = Screen.height;
		lastHudRect = hudRect;

		float offsetX = 0f;
		float offsetY = 0f;
		float activeWidth = Mathf.Max(1f, Screen.width);
		float activeHeight = Mathf.Max(1f, Screen.height);

		if (hudCamera != null)
		{
			offsetX = Mathf.Max(0f, hudRect.x * Screen.width);
			offsetY = Mathf.Max(0f, (1f - hudRect.yMax) * Screen.height);
			activeWidth = Mathf.Max(1f, hudRect.width * Screen.width);
			activeHeight = Mathf.Max(1f, hudRect.height * Screen.height);
		}

		float scale = Mathf.Max(0.1f, Mathf.Min(activeWidth / RefWidth, activeHeight / RefHeight));
		buttonRect = new Rect(
			offsetX + RefX * scale,
			offsetY + RefY * scale,
			RefButtonWidth * scale,
			RefButtonHeight * scale
		);
		fontSize = Mathf.Max(8, Mathf.RoundToInt(RefFontSize * scale));
	}

	private void OnGUI()
	{
		if (!isCheatsEnabled)
		{
			return;
		}

		if (buttonStyle == null)
		{
			buttonStyle = new GUIStyle(GUI.skin.button);
		}

		Camera hudCamera = FindHudCamera();
		Rect hudRect = (hudCamera != null) ? hudCamera.rect : new Rect(0f, 0f, 1f, 1f);

		if (Screen.width != lastScreenWidth
			|| Screen.height != lastScreenHeight
			|| !RectsApproximatelyEqual(hudRect, lastHudRect))
		{
			Recalculate(hudCamera, hudRect);
		}

		buttonStyle.fontSize = fontSize;
		buttonStyle.wordWrap = true;

		if (GUI.Button(buttonRect, "Open Cheats", buttonStyle))
		{
			Singleton<GameManager>.Instance.LoadCheatsPanel();
		}
	}
	#endregion
}