using UnityEngine;

public class InGameGUI : MonoBehaviour
{
	public GameObject buildMenuPrefab;

	public GameObject flightMenuPrefab;

	public GameObject previewMenuPrefab;

	public GameObject pauseMenuPrefab;

	public GameObject levelCompleteMenuPrefab;

	public GameObject tutorialBookMenuPrefab;

	public GameObject mechanicGiftScreenPrefab;

	public GameObject cakeRaceCompleteMenuPrefab;

	private GameObject buildMenuGo;

	private GameObject flightMenuGo;

	private GameObject previewMenuGo;

	private GameObject pauseMenuGo;

	private GameObject levelCompleteMenuGo;

	private GameObject tutorialBookMenuGo;

	private InGameBuildMenu buildMenu;

	private InGameFlightMenu flightMenu;

	private PreviewMenu previewMenu;

	private PausePage pauseMenu;

	private LevelComplete levelCompleteMenu;

	private TutorialBook tutorialBook;

	private GameObject currentMenu;

	public InGameBuildMenu BuildMenu
	{
		get
		{
			return buildMenu;
		}
	}

	public InGameFlightMenu FlightMenu
	{
		get
		{
			return flightMenu;
		}
	}

	public PreviewMenu PreviewMenu
	{
		get
		{
			return previewMenu;
		}
	}

	public PausePage PauseMenu
	{
		get
		{
			return pauseMenu;
		}
	}

	public LevelComplete LevelCompleteMenu
	{
		get
		{
			return levelCompleteMenu;
		}
	}

	public TutorialBook TutorialBook
	{
		get
		{
			return tutorialBook;
		}
	}

	private void Awake()
	{
		buildMenuGo = InstantiateMenu(buildMenuPrefab);
		flightMenuGo = InstantiateMenu(flightMenuPrefab);
		previewMenuGo = InstantiateMenu(previewMenuPrefab);
		pauseMenuGo = InstantiateMenu(pauseMenuPrefab);
		levelCompleteMenuGo = InstantiateMenu(levelCompleteMenuPrefab);
		tutorialBookMenuGo = InstantiateMenu(tutorialBookMenuPrefab);
		buildMenu = buildMenuGo.GetComponent<InGameBuildMenu>();
		flightMenu = flightMenuGo.GetComponent<InGameFlightMenu>();
		previewMenu = previewMenuGo.GetComponent<PreviewMenu>();
		pauseMenu = pauseMenuGo.GetComponent<PausePage>();
		levelCompleteMenu = levelCompleteMenuGo.GetComponent<LevelComplete>();
		tutorialBook = tutorialBookMenuGo.GetComponent<TutorialBook>();
	}

	private GameObject InstantiateMenu(GameObject prefab)
	{
		GameObject gameObject = Object.Instantiate(prefab);
		gameObject.name = prefab.name;
		gameObject.transform.position = base.transform.position;
		gameObject.transform.parent = base.transform;
		gameObject.SetActive(false);
		return gameObject;
	}

	private void OnEnable()
	{
		EventManager.Connect<GameStateChanged>(ReceiveGameStateChangedEvent);
	}

	private void OnDisable()
	{
		EventManager.Disconnect<GameStateChanged>(ReceiveGameStateChangedEvent);
	}

	private void ReceiveGameStateChangedEvent(GameStateChanged data)
	{
		switch (data.state)
		{
		case LevelManager.GameState.ShowingUnlockedParts:
			SetMenu(buildMenuGo);
			break;
		case LevelManager.GameState.Building:
			SetMenu(buildMenuGo);
			break;
		case LevelManager.GameState.Running:
		case LevelManager.GameState.Continue:
			SetMenu(flightMenuGo);
			break;
		case LevelManager.GameState.PreviewWhileBuilding:
			SetMenu(previewMenuGo);
			break;
		case LevelManager.GameState.PreviewWhileRunning:
			SetMenu(previewMenuGo);
			break;
		case LevelManager.GameState.PausedWhileBuilding:
			SetMenu(pauseMenuGo);
			break;
		case LevelManager.GameState.PausedWhileRunning:
			SetMenu(pauseMenuGo);
			break;
		case LevelManager.GameState.Completed:
			SetMenu(levelCompleteMenuGo);
			break;
		case LevelManager.GameState.TutorialBook:
			SetMenu(tutorialBookMenuGo);
			break;
		case LevelManager.GameState.MechanicGiftScreen:
			break;
		case LevelManager.GameState.LootCrateOpening:
			SetMenu(null);
			break;
		case LevelManager.GameState.CakeRaceCompleted:
			break;
		case LevelManager.GameState.Preview:
		case LevelManager.GameState.PreviewMoving:
		case LevelManager.GameState.IngamePurchase:
		case LevelManager.GameState.AutoBuilding:
		case LevelManager.GameState.Purchasing:
		case LevelManager.GameState.Snapshot:
		case LevelManager.GameState.MechanicInfoScreen:
		case LevelManager.GameState.SuperAutoBuilding:
		case LevelManager.GameState.CustomizingPart:
		case LevelManager.GameState.CakeRaceExploding:
			break;
		}
	}

	private void SetMenu(GameObject menu)
	{
		if (!(menu == currentMenu))
		{
			ShowCurrentMenu(false);
			currentMenu = menu;
			if ((bool)currentMenu)
			{
				currentMenu.SetActive(true);
			}
		}
	}

	public void ShowCurrentMenu(bool show = true)
	{
		if ((bool)currentMenu)
		{
			currentMenu.SetActive(show);
		}
	}

	public void Hide()
	{
		base.gameObject.SetActive(false);
	}

	public void Show()
	{
		base.gameObject.SetActive(true);
	}
}
