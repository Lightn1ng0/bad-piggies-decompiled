using System;
using System.Collections.Generic;
using UnityEngine;

public class CheatsUtility : WPFMonoBehaviour
{
	private const float RefWidth = 1920f;

	private const float RefHeight = 1080f;

	// Exact 1920x1080 values (when Screen.dpi < 1f)
	private const float RefButtonWidthNoDpi = 600f;

	private const float RefButtonHeightNoDpi = 180f;

	private const float RefFontSizeNoDpi = 25f;

	private const float RefScrollbarWidth = 96f;

	[SerializeField]
	private TextMesh textMesh;

	private float m_buttonHeight;

	private float m_buttonWidth;

	private bool m_isRegisteringDevice;

	private GUISkin cheatSkin;

	private bool skinInitialized;

	private Vector2 scrollbarPosition = Vector2.zero;

	private int rowItems = 3;

	public static string versionStatusCheat = "cheatMimicOlderVersion";

	private static List<string> gameModeNames = new List<string> { "None", "Cake Race\nPreview Mode" };

	private int currentButtonIndex;

	private int lastScreenWidth = -1;

	private int lastScreenHeight = -1;

	private Rect lastHudRect = new Rect(-1f, -1f, -1f, -1f);

	private float offsetX;

	private float offsetY;

	private float activeWidth;

	private float activeHeight;

	private float scale = 1f;

	private int computedFontSize = 15;

	private GUIStyle buttonStyle;

	private GUIStyle labelStyle;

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

	private void RecalculateLayout(Camera hudCamera, Rect hudRect)
	{
		lastScreenWidth = Screen.width;
		lastScreenHeight = Screen.height;
		lastHudRect = hudRect;

		if (hudCamera != null)
		{
			offsetX = Mathf.Max(0f, hudRect.x * Screen.width);
			offsetY = Mathf.Max(0f, (1f - hudRect.yMax) * Screen.height);
			activeWidth = Mathf.Max(1f, hudRect.width * Screen.width);
			activeHeight = Mathf.Max(1f, hudRect.height * Screen.height);
		}
		else
		{
			offsetX = 0f;
			offsetY = 0f;
			activeWidth = Mathf.Max(1f, Screen.width);
			activeHeight = Mathf.Max(1f, Screen.height);
		}

		scale = Mathf.Max(0.1f, Mathf.Min(activeWidth / RefWidth, activeHeight / RefHeight));

		float dpi = Screen.dpi;
		if (dpi < 1f)
		{
			rowItems = 3;
			m_buttonWidth = RefButtonWidthNoDpi * scale;
			m_buttonHeight = RefButtonHeightNoDpi * scale;
			computedFontSize = Mathf.Max(8, Mathf.RoundToInt(RefFontSizeNoDpi * scale));
		}
		else
		{
			// Equivalent to original DPI formula evaluated at 1920x1080 and scaled uniformly
			float refNum = RefWidth / dpi * 0.5f;
			rowItems = Mathf.Clamp((int)refNum, 3, 10);
			float refButtonWidth = RefWidth * (1f / (1.1f * (float)rowItems));
			float refValue = RefHeight / dpi;
			float refButtonHeight = RefHeight * (1f / Mathf.Clamp(refValue, 3f, 10f));
			float refFont = Mathf.FloorToInt(0.1f * dpi + 2f);

			m_buttonWidth = refButtonWidth * scale;
			m_buttonHeight = refButtonHeight * scale;
			computedFontSize = Mathf.Max(8, Mathf.RoundToInt(refFont * scale));
		}

		// Prevent right-edge row overflow inside activeWidth
		float scrollbarW = Mathf.Max(12f, RefScrollbarWidth * scale);
		float usableWidth = Mathf.Max(60f, activeWidth - scrollbarW - 16f * scale);
		float maxRowButtonWidth = usableWidth / Mathf.Max(1, rowItems);
		if (m_buttonWidth > maxRowButtonWidth)
		{
			m_buttonWidth = maxRowButtonWidth;
		}
	}

	private void Start()
	{
		Camera hudCamera = FindHudCamera();
		Rect hudRect = (hudCamera != null) ? hudCamera.rect : new Rect(0f, 0f, 1f, 1f);
		RecalculateLayout(hudCamera, hudRect);

		string text = "sir";
		if (!string.IsNullOrEmpty(SystemInfo.deviceName))
		{
			text = SystemInfo.deviceName;
		}
		if (text.Length > 10)
		{
			text = "\n" + text;
		}
		if (textMesh != null)
		{
			textMesh.text = "Jolly good day, " + text;
		}
	}

	private void DrawButton(string label, Action onClick)
	{
		if (currentButtonIndex == 0 || currentButtonIndex % rowItems == 0)
		{
			if (currentButtonIndex != 0)
			{
				GUILayout.EndHorizontal();
			}
			GUILayout.BeginHorizontal();
			GUILayout.Space(10f * scale); // or 10f for fixed 10px
		}
		if (GUILayout.Button(label, buttonStyle, GUILayout.Width(m_buttonWidth), GUILayout.Height(m_buttonHeight)) && onClick != null)
		{
			onClick();
		}
		currentButtonIndex++;
	}
	private void BeginGrid()
	{
		currentButtonIndex = 0;
	}

	private void EndGrid()
	{
		if (currentButtonIndex > 0)
		{
			GUILayout.EndHorizontal();
		}
	}

	private void OnGUI()
	{
		Camera hudCamera = FindHudCamera();
		Rect hudRect = (hudCamera != null) ? hudCamera.rect : new Rect(0f, 0f, 1f, 1f);

		if (Screen.width != lastScreenWidth
			|| Screen.height != lastScreenHeight
			|| !RectsApproximatelyEqual(hudRect, lastHudRect))
		{
			RecalculateLayout(hudCamera, hudRect);
		}

		if (!skinInitialized)
		{
			cheatSkin = GUI.skin;
			buttonStyle = new GUIStyle(cheatSkin.button);
			labelStyle = new GUIStyle(cheatSkin.label);
			skinInitialized = true;
		}

		float scrollbarW = Mathf.Max(12f, RefScrollbarWidth * scale);
		cheatSkin.label.fontSize = computedFontSize;
		cheatSkin.button.fontSize = computedFontSize;
		cheatSkin.button.wordWrap = true;
		labelStyle.fontSize = computedFontSize;
		labelStyle.wordWrap = true;
		buttonStyle.fontSize = computedFontSize;
		buttonStyle.wordWrap = true;
		GUI.skin.verticalScrollbar.fixedWidth = scrollbarW;
		GUI.skin.verticalScrollbarThumb.fixedWidth = scrollbarW;

		float gridPad = 10f * scale; // or 10f for fixed 10px
		float scrollHeight = Mathf.Max(60f, activeHeight - activeHeight * 0.1f);
		float viewWidth = Mathf.Max(1f, activeWidth - scrollbarW - 8f * scale);
		int totalButtons = 20;
		int rows = Mathf.Max(1, Mathf.CeilToInt((float)totalButtons / Mathf.Max(1, rowItems)));
		float viewHeight = Mathf.Max(scrollHeight, gridPad + rows * (m_buttonHeight + 8f * scale));

		scrollbarPosition = GUI.BeginScrollView(
			new Rect(offsetX, offsetY, activeWidth, scrollHeight),
			scrollbarPosition,
			new Rect(0f, 0f, viewWidth, viewHeight)
		);
		GUILayout.BeginVertical();
		BeginGrid();
		GUILayout.Space(gridPad);

		if (Application.targetFrameRate == 60)
		{
			DrawButton("Set unlimited target FPS", delegate
			{
				PerformanceMetrics.Instance.Toggle();
				Application.targetFrameRate = -1;
			});
		}
		else
		{
			DrawButton("Set default target FPS", delegate
			{
				PerformanceMetrics.Instance.Toggle();
				Application.targetFrameRate = 60;
			});
		}

		DrawButton("Reset progress", delegate
		{
			GameProgress.DeleteAll();
			GameProgress.Save();
			UserSettings.DeleteAll();
			UserSettings.Save();
			PlayerPrefs.DeleteAll();
			PlayerPrefs.Save();
			GameProgress.SetBool("ChiefPigExploded", true);
			GameProgress.SetSandboxUnlocked("S-M", true);
			GameProgress.SetSandboxUnlocked("S-F", true);
			UnlockParts(BasePart.PartTier.Common, CustomizationManager.PartFlags.Locked | CustomizationManager.PartFlags.Craftable);
			UnlockParts(BasePart.PartTier.Rare, CustomizationManager.PartFlags.Locked | CustomizationManager.PartFlags.Craftable);
			UnlockParts(BasePart.PartTier.Epic, CustomizationManager.PartFlags.Locked | CustomizationManager.PartFlags.Craftable);
			UnlockParts(BasePart.PartTier.Legendary, CustomizationManager.PartFlags.Locked | CustomizationManager.PartFlags.Craftable);
		});

		DrawButton("Unlock all levels", delegate
		{
			GameProgress.SetBool("UnlockAllLevels", true);
		});

		DrawButton("Unlock all sandboxes", delegate
		{
			GameProgress.UnlockButton("EpisodeButtonSandbox");
			foreach (SandboxLevels.LevelData level2 in WPFMonoBehaviour.gameData.m_sandboxLevels.Levels)
			{
				if (!(level2.m_identifier == "S-F") && !(level2.m_identifier == "S-M"))
				{
					GameProgress.SetSandboxUnlocked(level2.m_identifier, true);
				}
			}
		});

		DrawButton("Add 10 Glue, Magnet, Turbo, Autobuilds and NightVision", delegate
		{
			GameProgress.AddSuperGlue(10);
			GameProgress.AddSuperMagnet(10);
			GameProgress.AddTurboCharge(10);
			GameProgress.AddBluePrints(10);
			GameProgress.AddNightVision(10);
		});

		DrawButton("Add some desserts", delegate
		{
			int count = WPFMonoBehaviour.gameData.m_desserts.Count;
			int num = UnityEngine.Random.Range(1, count);
			for (int i = 0; i < num; i++)
			{
				string dessertName = WPFMonoBehaviour.gameData.m_desserts[UnityEngine.Random.Range(0, count)].name;
				GameProgress.AddDesserts(dessertName, UnityEngine.Random.Range(1, 6));
			}
		});

		int xmas = PlayerPrefs.GetInt("NoXMAS");
		if (xmas == 1)
		{
			DrawButton("FORCE XMAS: ON", delegate
			{
				PlayerPrefs.SetInt("NoXMAS", 2);
				PlayerPrefs.Save();
			});
		}
		else if (xmas == 2)
		{
			DrawButton("FORCE XMAS: OFF", delegate
			{
				PlayerPrefs.SetInt("NoXMAS", 0);
				PlayerPrefs.Save();
			});
		}
		else
		{
			DrawButton("FORCE XMAS: DEFAULT", delegate
			{
				PlayerPrefs.SetInt("NoXMAS", 1);
				PlayerPrefs.Save();
			});
		}

		EndGrid();
		GUILayout.EndVertical();
		GUI.EndScrollView();

		float pad = 10f * scale; // or 10f for fixed 10px
		string debugText = "Debug (v 0.1.0)";

		GUIStyle rightLabelStyle = new GUIStyle(labelStyle)
		{
			wordWrap = false,
			alignment = TextAnchor.MiddleRight
		};

		Vector2 textSize = rightLabelStyle.CalcSize(new GUIContent(debugText));
		float labelWidth = Mathf.Max(1f, textSize.x);
		float labelHeight = Mathf.Max(1f, textSize.y);
		float labelX = offsetX + activeWidth - pad - labelWidth;
		float labelY = offsetY + activeHeight - pad - labelHeight;

		GUI.Label(
			new Rect(labelX, labelY, labelWidth, labelHeight),
			debugText,
			rightLabelStyle
		);

		float bottomOffset = 10f * scale; // or 10f for fixed 10px
		float buttonHeight = activeHeight * 0.08f;
		float buttonY = offsetY + activeHeight - buttonHeight - bottomOffset;

		if (GUI.Button(
			new Rect(offsetX + activeWidth * 0.2f, buttonY, activeWidth * 0.6f, buttonHeight),
			"Back to Main Menu",
			buttonStyle
		))
		{
			Singleton<GameManager>.Instance.LoadMainMenu(false);
		}
	}

	private void UnlockParts(BasePart.PartTier tier, CustomizationManager.PartFlags flags)
	{
		List<BasePart> allTierParts = CustomizationManager.GetAllTierParts(tier, flags);
		if (allTierParts != null && allTierParts.Count != 0)
		{
			for (int i = 0; i < allTierParts.Count; i++)
			{
				CustomizationManager.UnlockPart(allTierParts[i], "Cheat");
			}
		}
	}
}