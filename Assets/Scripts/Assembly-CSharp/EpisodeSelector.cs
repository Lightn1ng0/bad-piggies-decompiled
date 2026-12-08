using System.Collections.Generic;
using UnityEngine;

public class EpisodeSelector : MonoBehaviour
{
	[SerializeField]
	private GameData gameData;

	[SerializeField]
	private List<GameObject> m_episodes = new List<GameObject>();

	[SerializeField]
	private float MinGap = 6f;

	[SerializeField]
	private float MaxGap = 6f;

	[SerializeField]
	private float EdgeMargin = 0.65f;

	[SerializeField]
	private GameObject m_pageDot;

	[SerializeField]
	private GameObject m_leftScroll;

	[SerializeField]
	private GameObject m_rightScroll;

	[SerializeField]
	private float m_scrollButtonMargin = 0.5f;

	private int m_hudWidth;

	private int m_hudHeight;

	private Camera m_hudCamera;

	private int m_episodesPerPage;

	private int m_pageCount;

	private int m_page;

	private List<PageDot> m_dotsList = new List<PageDot>();

	private bool m_interacting;

	private Vector2 m_initialInputPos;

	private Vector2 m_lastInputPos;

	private float m_leftDragLimit;

	private float m_rightDragLimit;

	private GameObject m_scrollPivot;

	private int HudWidth
	{
		get { return m_hudCamera != null ? m_hudCamera.pixelWidth : Screen.width; }
	}

	private int HudHeight
	{
		get { return m_hudCamera != null ? m_hudCamera.pixelHeight : Screen.height; }
	}

	public int CurrentPage
	{
		get
		{
			if (m_hudCamera == null || m_pageCount <= 1)
			{
				return 0;
			}
			float pageWorldWidth = Mathf.Abs(m_hudCamera.ScreenToWorldPoint(new Vector3(HudWidth, 0f, 0f)).x - m_hudCamera.ScreenToWorldPoint(new Vector3(0f, 0f, 0f)).x);
			if (pageWorldWidth <= Mathf.Epsilon)
			{
				return 0;
			}
			return Mathf.Clamp(Mathf.RoundToInt(m_scrollPivot.transform.localPosition.x / pageWorldWidth), 0, m_pageCount - 1);
		}
	}

	public List<GameObject> Episodes
	{
		get
		{
			return m_episodes;
		}
	}

	private void Awake()
	{
		Singleton<GameManager>.Instance.CreateMenuBackground();

		GameObject hudObject = GameObject.FindGameObjectWithTag("HUDCamera");
		m_hudCamera = hudObject != null ? hudObject.GetComponent<Camera>() : Camera.main;

		m_scrollPivot = transform.Find("ScrollPivot").gameObject;
		for (int i = 0; i < m_episodes.Count; i++)
		{
			m_episodes[i] = Object.Instantiate(m_episodes[i]);
			m_episodes[i].transform.parent = m_scrollPivot.transform;
		}

		m_hudWidth = HudWidth;
		m_hudHeight = HudHeight;

		Layout();
		if (m_pageCount > 1)
		{
			CreatePageDots();
		}
		SetPage(UserSettings.GetInt(Singleton<GameManager>.Instance.CurrentSceneName + "_active_page"));
	}

	private Vector3 GetTargetPivotPositionForPage(int page)
	{
		float x = 0f - m_hudCamera.ScreenToWorldPoint(new Vector3(HudWidth / 2 + HudWidth * page, 0f, 0f)).x;
		return new Vector3(x, m_scrollPivot.transform.localPosition.y, m_scrollPivot.transform.localPosition.z);
	}

	private void SetPage(int page)
	{
		m_page = Mathf.Clamp(page, 0, Mathf.Max(0, m_pageCount - 1));
		if (m_hudCamera != null)
		{
			m_scrollPivot.transform.localPosition = GetTargetPivotPositionForPage(m_page);
		}
		UpdateDots();
	}

	private void UpdateDots()
	{
		for (int i = 0; i < m_dotsList.Count; i++)
		{
			if (i == m_page)
			{
				m_dotsList[i].Enable();
			}
			else
			{
				m_dotsList[i].Disable();
			}
		}
	}

	public void NextPage()
	{
		m_page = Mathf.Clamp(m_page + 1, 0, Mathf.Max(0, m_pageCount - 1));
		UpdateDots();
	}

	public void PreviousPage()
	{
		m_page = Mathf.Clamp(m_page - 1, 0, Mathf.Max(0, m_pageCount - 1));
		UpdateDots();
	}

	private void OnEnable()
	{
		KeyListener.keyReleased += HandleKeyListenerkeyReleased;
		KeyListener.mouseWheel += HandleKeyListenerMouseWheel;
		SetPage(UserSettings.GetInt(Singleton<GameManager>.Instance.CurrentSceneName + "_active_page"));
	}

	private void OnDisable()
	{
		KeyListener.keyReleased -= HandleKeyListenerkeyReleased;
		KeyListener.mouseWheel -= HandleKeyListenerMouseWheel;
	}

	private void Update()
	{
		if (m_hudCamera == null)
		{
			return;
		}

		if (m_hudWidth != HudWidth || m_hudHeight != HudHeight)
		{
			m_hudWidth = HudWidth;
			m_hudHeight = HudHeight;
			SetPage(0);
			Layout();

			Transform dotsTransform = base.transform.Find("PageDots");
			int childCount = dotsTransform != null ? dotsTransform.childCount : 0;
			if ((m_pageCount > 1 && dotsTransform == null) || childCount <= 1)
			{
				CreatePageDots();
			}
			else if (m_pageCount <= 1 && childCount >= 1)
			{
				dotsTransform.gameObject.SetActive(false);
			}
			else if (m_pageCount > 1 && childCount >= 1)
			{
				UpdateDots();
			}
		}

		if (m_pageCount <= 1)
		{
			return;
		}

		if (!m_interacting)
		{
			Vector3 targetPos = GetTargetPivotPositionForPage(m_page);
			m_scrollPivot.transform.localPosition += (targetPos - m_scrollPivot.transform.localPosition) * Time.deltaTime * 4f;
			float magnitude = (targetPos - m_scrollPivot.transform.localPosition).magnitude;
			if (magnitude < 1f)
			{
				if (UserSettings.GetInt(Singleton<GameManager>.Instance.CurrentSceneName + "_active_page", -1) != m_page)
				{
					UserSettings.SetInt(Singleton<GameManager>.Instance.CurrentSceneName + "_active_page", m_page);
				}
				m_rightScroll.SetActive(true);
				m_leftScroll.SetActive(true);
			}
			else
			{
				m_rightScroll.SetActive(false);
				m_leftScroll.SetActive(false);
			}

			if (CurrentPage == 0)
			{
				m_leftScroll.SetActive(false);
			}
			if (CurrentPage >= m_pageCount - 1)
			{
				m_rightScroll.SetActive(false);
			}
		}

		GuiManager.Pointer pointer = GuiManager.GetPointer();
		if (pointer.down && pointer.widget != m_leftScroll.GetComponent<Widget>() && pointer.widget != m_rightScroll.GetComponent<Widget>())
		{
			m_initialInputPos = pointer.position;
			m_lastInputPos = pointer.position;
			m_interacting = true;
		}

		if (pointer.dragging && m_interacting)
		{
			Vector3 prevWorld = m_hudCamera.ScreenToWorldPoint(m_lastInputPos);
			Vector3 currWorld = m_hudCamera.ScreenToWorldPoint(pointer.position);
			m_lastInputPos = pointer.position;
			float deltaX = currWorld.x - prevWorld.x;

			m_scrollPivot.transform.localPosition = new Vector3(
				Mathf.Clamp(m_scrollPivot.transform.localPosition.x + deltaX, m_rightDragLimit, m_leftDragLimit),
				m_scrollPivot.transform.localPosition.y,
				m_scrollPivot.transform.localPosition.z
			);

			Vector3 initWorld = m_hudCamera.ScreenToWorldPoint(m_initialInputPos);
			if (Mathf.Abs(currWorld.x - initWorld.x) > 0.2f)
			{
				m_rightScroll.SetActive(false);
				m_leftScroll.SetActive(false);
			}
			if (Mathf.Abs(currWorld.x - initWorld.x) > 1f)
			{
				Singleton<GuiManager>.Instance.ResetFocus();
			}
		}

		if (!pointer.up || !m_interacting)
		{
			return;
		}

		float swipeDeltaX = m_lastInputPos.x - m_initialInputPos.x;
		float swipeThreshold = HudWidth / 16f;
		if (swipeDeltaX < -swipeThreshold)
		{
			m_page = Mathf.Clamp(m_page + 1, 0, m_pageCount - 1);
			UpdateDots();
		}
		else if (swipeDeltaX > swipeThreshold)
		{
			m_page = Mathf.Clamp(m_page - 1, 0, m_pageCount - 1);
			UpdateDots();
		}

		m_page = Mathf.Clamp(m_page, 0, m_pageCount - 1);
		m_interacting = false;
	}

	private void Layout()
	{
		if (m_hudCamera == null || m_episodes.Count == 0)
		{
			m_pageCount = 0;
			return;
		}

		float worldWidth = 2f * m_hudCamera.orthographicSize * (float)HudWidth / (float)Mathf.Max(1, HudHeight);
		int count = m_episodes.Count;
		Vector2 size = m_episodes[0].GetComponent<Sprite>().Size;
		float sidePadding = EdgeMargin + size.x / 2f + m_scrollButtonMargin;
		float y = 1f;
		Vector3 vector = new Vector3((0f - worldWidth) / 2f + sidePadding, y);
		float usableWidth = worldWidth - 2f * sidePadding;
		float gap = count > 1 ? usableWidth / (float)(count - 1) : MaxGap;

		if (gap < MinGap)
		{
			MinGap = 6.5f;
			EdgeMargin = 2f;
			sidePadding = EdgeMargin + size.x / 2f + m_scrollButtonMargin;
			y = 1f;
			vector = new Vector3((0f - worldWidth) / 2f + sidePadding, y);
			usableWidth = worldWidth - 2f * sidePadding;
			m_episodesPerPage = Mathf.Max(1, (int)(usableWidth / MinGap) + 1);
			if (m_episodesPerPage < count && gameData != null && gameData.m_episodeLevels.Count > 0 && m_episodesPerPage > gameData.m_episodeLevels.Count)
			{
				m_episodesPerPage = gameData.m_episodeLevels.Count;
			}
			vector.x = (0f - (float)(m_episodesPerPage - 1) * MinGap) / 2f;
			gap = MinGap;
			m_pageCount = m_episodes.Count / m_episodesPerPage + ((m_episodes.Count % m_episodesPerPage != 0) ? 1 : 0);
		}
		else if (gap > MaxGap)
		{
			m_pageCount = 1;
			vector.x += (gap - MaxGap) * (float)(count - 1) / 2f;
			gap = MaxGap;
		}
		else
		{
			m_pageCount = 1;
		}

		if (m_pageCount == 1)
		{
			for (int i = 0; i < count; i++)
			{
				m_episodes[i].transform.position = vector + Vector3.right * gap * i;
			}
		}
		else
		{
			Vector3 vector2 = vector;
			int num5 = 0;
			int num6 = 0;
			while (num5 < count)
			{
				int num7 = m_episodesPerPage;
				if (num7 > count - num5)
				{
					num7 = count - num5;
				}
				vector2.x = (0f - (float)(num7 - 1) * MinGap) / 2f;
				vector = vector2 + (float)num6 * worldWidth * Vector3.right;
				for (int j = 0; j < num7; j++)
				{
					m_episodes[num5].transform.position = vector + Vector3.right * gap * j;
					num5++;
					if (num5 >= count)
					{
						break;
					}
				}
				num6++;
			}
		}

		m_rightDragLimit = 0f - m_hudCamera.ScreenToWorldPoint(new Vector3((float)(HudWidth * m_pageCount) - EdgeMargin, 0f, 0f)).x;
		m_leftDragLimit = 0f - m_hudCamera.ScreenToWorldPoint(new Vector3(EdgeMargin, 0f, 0f)).x;

		if (m_pageCount <= 1)
		{
			m_leftScroll.SetActive(false);
			m_rightScroll.SetActive(false);
		}
	}

	private void CreatePageDots()
	{
		if (m_hudCamera == null)
		{
			return;
		}

		Transform existing = transform.Find("PageDots");
		if (existing != null)
		{
			Destroy(existing.gameObject);
		}
		m_dotsList.Clear();

		Vector3 position = -Vector3.up * m_hudCamera.orthographicSize / 1.25f;
		GameObject gameObject = new GameObject("PageDots");
		gameObject.transform.position = position;
		gameObject.transform.rotation = Quaternion.identity;
		gameObject.transform.SetParent(transform);

		float num = (0f - (float)m_pageCount) / 2f * 1.2f;
		for (int i = 0; i < m_pageCount; i++)
		{
			GameObject gameObject2 = Object.Instantiate(m_pageDot);
			gameObject2.transform.SetParent(gameObject.transform);
			gameObject2.transform.localPosition = new Vector3(num + (float)i * 1.2f, 0f, -95f);
			gameObject2.name = "Dot" + (i + 1);
			PageDot component = gameObject2.GetComponent<PageDot>();
			m_dotsList.Add(component);
		}
		UpdateDots();
	}

	private bool isInInteractiveArea(Vector2 touchPos)
	{
		return touchPos.y > (float)HudHeight * 0.1f && touchPos.y < (float)HudHeight * 0.8f;
	}

	public void GoToMainMenu()
	{
		Singleton<GameManager>.Instance.LoadMainMenu(false);
	}

	private void HandleKeyListenerkeyReleased(KeyCode obj)
	{
		if (obj == KeyCode.Escape)
		{
			GoToMainMenu();
		}
		else if (obj == KeyCode.RightArrow && m_rightScroll.activeInHierarchy)
		{
			NextPage();
		}
		else if (obj == KeyCode.LeftArrow && m_leftScroll.activeInHierarchy)
		{
			PreviousPage();
		}
	}

	private void HandleKeyListenerMouseWheel(float delta)
	{
		if (delta < 0f && m_rightScroll.activeInHierarchy && !m_interacting)
		{
			NextPage();
		}
		else if (delta > 0f && m_leftScroll.activeInHierarchy && !m_interacting)
		{
			PreviousPage();
		}
	}
}