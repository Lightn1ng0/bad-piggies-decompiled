using System.Collections.Generic;
using UnityEngine;

public class Kicker : BasePart
{
	private bool m_isTriggered;

	private List<Joint> m_JointsToBreak;

	private GameObject[] m_colorMarks = new GameObject[8];

	public override Direction EffectDirection()
	{
		return BasePart.Rotate(Direction.Right, m_gridRotation);
	}

	public override void SetRotation(GridRotation rotation)
	{
		m_gridRotation = rotation;
		SetColorMark();
	}

	private void SetColorMark()
	{
		int num = m_colorMarks.Length;
		while (--num >= 0)
		{
			if ((bool)m_colorMarks[num])
			{
				m_colorMarks[num].GetComponent<Renderer>().enabled = false;
			}
		}
		if ((bool)m_colorMarks[(int)m_gridRotation])
		{
			m_colorMarks[(int)m_gridRotation].GetComponent<Renderer>().enabled = true;
		}
	}

	public override void Awake()
	{
		base.Awake();
		m_colorMarks[0] = base.transform.Find("Deg0").gameObject;
		m_colorMarks[1] = base.transform.Find("Deg90").gameObject;
		m_colorMarks[2] = base.transform.Find("Deg180").gameObject;
		m_colorMarks[3] = base.transform.Find("Deg270").gameObject;
		SetColorMark();
	}

	public override void Initialize()
	{
		if (!(WPFMonoBehaviour.levelManager.ContraptionRunning == null))
		{
			m_JointsToBreak = WPFMonoBehaviour.levelManager.ContraptionRunning.FindPartFixedJoints(this);
			base.contraption.ChangeOneShotPartAmount(m_partType, EffectDirection(), 1);
		}
	}

	protected override void OnTouch()
	{
		if (m_isTriggered)
		{
			return;
		}
		m_isTriggered = true;
		Singleton<AudioManager>.Instance.SpawnOneShotEffect(WPFMonoBehaviour.gameData.commonAudioCollection.kickerDetach, base.transform.position);
		base.contraption.ChangeOneShotPartAmount(m_partType, EffectDirection(), -1);
		for (int i = 0; i < m_JointsToBreak.Count; i++)
		{
			if ((bool)m_JointsToBreak[i])
			{
				Object.Destroy(m_JointsToBreak[i]);
				BasePart component = m_JointsToBreak[i].gameObject.GetComponent<BasePart>();
				if ((bool)component)
				{
					component.HandleJointBreak(1000f, false);
				}
			}
			m_JointsToBreak[i] = null;
		}
		m_JointsToBreak.Clear();
	}
}
