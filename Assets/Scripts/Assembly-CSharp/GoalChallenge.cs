using UnityEngine;

public class GoalChallenge : WPFMonoBehaviour
{
	[SerializeField]
	private Challenge.IconPlacement m_icon;

	[SerializeField]
	private GameObject m_tutorialPage;

	public Challenge.IconPlacement Icon
	{
		get
		{
			return m_icon;
		}
	}

	public GameObject TutorialPage
	{
		get
		{
			return m_tutorialPage;
		}
	}
}
