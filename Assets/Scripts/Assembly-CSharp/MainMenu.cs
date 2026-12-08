using System.Collections;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
	[SerializeField]
	private GameObject mainMenuNode;

	[SerializeField]
	private GameObject creditsMenu;

	private GameObject creditsMenuInstance;

	[SerializeField]
	private GameObject m_confirmationPopup;

	[SerializeField]
	private GameObject m_settingsPopup;

	[SerializeField]
	private UnityEngine.Animation gearButtonAnimation;

	[SerializeField]
	private GameObject lockScreen;

	[SerializeField]
	private GameObject optionsNotConnectedBubble;

	private static bool s_optionsBubbleShowed;

	[SerializeField]
	private GameObject m_socialButton;

	[SerializeField]
	private GameObject m_infoButton;

	[SerializeField]
	private GameObject m_iapButton;

	public Transform startLayout;

	private static bool isGameHallExitOpened;

	private bool bInfoButtonsOut;

	private bool CakeRaceIntroShown
	{
		get
		{
			return GameProgress.GetBool("CakeRaceIntroShown");
		}
		set
		{
			GameProgress.SetBool("CakeRaceIntroShown", value);
		}
	}

	private void Awake()
	{
		isGameHallExitOpened = false;
		Assert.IsValid(mainMenuNode, "mainMenuNode");
		Assert.IsValid(creditsMenu, "creditsMenuPrefab");
	}

	private void OnEnable()
	{
		KeyListener.keyReleased += HandleKeyListenerKeyReleased;
	}

	private void OnDisable()
	{
		KeyListener.keyReleased -= HandleKeyListenerKeyReleased;
	}

	public bool IsUserInMainMenu()
	{
		if (!mainMenuNode.activeInHierarchy)
		{
			return false;
		}
		GameObject gameObject = GameObject.Find("StartButton");
		Vector3 position = gameObject.transform.position;
		Vector3 position2 = Singleton<GuiManager>.Instance.FindCamera().transform.position;
		RaycastHit hitInfo;
		return Physics.Raycast(position2, (position - position2) * 1.1f, out hitInfo) && hitInfo.collider.gameObject == gameObject;
	}

	private void HandleKeyListenerKeyReleased(KeyCode keyCode)
	{
		if (keyCode == KeyCode.Escape)
		{
			if (creditsMenuInstance != null && creditsMenuInstance.activeInHierarchy)
			{
				CloseCredits();
			}
			else if (m_confirmationPopup != null && m_confirmationPopup.activeInHierarchy)
			{
				m_confirmationPopup.GetComponent<ConfirmationPopup>().DismissDialog();
			}
			else if (mainMenuNode != null && mainMenuNode.activeInHierarchy)
			{
				OpenConfirmationPopup();
			}
		}
		if (keyCode == KeyCode.Return && m_confirmationPopup != null && m_confirmationPopup.activeInHierarchy)
		{
			Application.Quit();
		}
	}

	private void InitButtons()
	{
		GameObject gameObject = GameObject.Find("HDBadge");
		if (gameObject != null)
		{
			gameObject.SetActive(PlayerPrefs.GetInt("HDBADGE") == 1);
		}
	}

	private void Start()
	{
		creditsMenuInstance = UnityEngine.Object.Instantiate(creditsMenu);
		creditsMenuInstance.SetActive(false);
		InitButtons();
	}

	public void OpenLevelMenu()
	{
		if (!isGameHallExitOpened)
		{
			Singleton<GameManager>.Instance.LoadEpisodeSelection(false);
		}
	}

	public void CloseCredits()
	{
		if (!isGameHallExitOpened)
		{
			mainMenuNode.SetActive(true);
			creditsMenuInstance.SetActive(false);
		}
	}

	public void OpenCredits()
	{
		if (!isGameHallExitOpened)
		{
			m_settingsPopup.SetActive(false);
			mainMenuNode.SetActive(false);
			creditsMenuInstance.SetActive(true);
		}
	}

	public void InfoButtonPressed()
	{
		GameObject gameObject = GameObject.Find("InfoButtons");
		GameObject gameObject2 = GameObject.Find("GearButton");
		if (!gameObject.GetComponent<UnityEngine.Animation>().isPlaying)
		{
			bool reverse = bInfoButtonsOut;
			InitAnimationStates(reverse, gameObject.GetComponent<UnityEngine.Animation>()["PlaceholderAnimation"], gameObject2.GetComponent<UnityEngine.Animation>()["GearAnimation"]);
			gameObject2.GetComponent<UnityEngine.Animation>().Play();
			gameObject.GetComponent<UnityEngine.Animation>().Play();
			bInfoButtonsOut = !bInfoButtonsOut;
		}
	}

	private void InitAnimationStates(bool reverse, params UnityEngine.AnimationState[] states)
	{
		foreach (UnityEngine.AnimationState animationState in states)
		{
			animationState.speed = ((!reverse) ? 1 : (-1));
			animationState.time = ((!reverse) ? 0f : animationState.length);
		}
	}

	public void ShowAboutScreen()
	{
		if (!isGameHallExitOpened)
		{
			GameObject original = Resources.Load("UI/AboutPage", typeof(GameObject)) as GameObject;
			UnityEngine.Object.Instantiate(original);
		}
	}

	public void OpenConfirmationPopup()
	{
		m_confirmationPopup.SetActive(true);
	}

	public void SetFullscreen()
	{
		Singleton<GuiManager>.Instance.SetFullscreen();
	}

	private void OnApplicationFocus(bool focus)
	{
		if (focus && isGameHallExitOpened)
		{
			isGameHallExitOpened = false;
		}
	}
}
