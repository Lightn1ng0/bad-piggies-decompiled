using UnityEngine;

public class SpotLight : BasePart
{
	private bool activated;

	private GameObject m_leftAttachment;

	private GameObject m_rightAttachment;

	private GameObject m_topAttachment;

	private GameObject m_bottomAttachment;

	private GameObject m_bottomLeftAttachment;

	private GameObject m_bottomRightAttachment;

	private GameObject m_topLeftAttachment;

	private GameObject m_topRightAttachment;

	private PointLightSource lightSource;

	[SerializeField]
	private GameObject m_lightConeContainer;

	private float m_lightConeTargetScale;

	public override void Awake()
	{
		base.Awake();
		m_leftAttachment = base.transform.Find("LeftAttachment").gameObject;
		m_rightAttachment = base.transform.Find("RightAttachment").gameObject;
		m_topAttachment = base.transform.Find("TopAttachment").gameObject;
		m_bottomAttachment = base.transform.Find("BottomAttachment").gameObject;
		m_bottomLeftAttachment = base.transform.Find("BottomLeftAttachment").gameObject;
		m_bottomRightAttachment = base.transform.Find("BottomRightAttachment").gameObject;
		m_topLeftAttachment = base.transform.Find("TopLeftAttachment").gameObject;
		m_topRightAttachment = base.transform.Find("TopRightAttachment").gameObject;
		m_leftAttachment.SetActive(false);
		m_rightAttachment.SetActive(false);
		m_topAttachment.SetActive(false);
		m_bottomAttachment.SetActive(false);
		m_bottomLeftAttachment.SetActive(false);
		m_bottomRightAttachment.SetActive(false);
		m_topLeftAttachment.SetActive(false);
		m_topRightAttachment.SetActive(false);
		lightSource = GetComponentInChildren<PointLightSource>();
		if (m_lightConeContainer != null)
		{
			m_lightConeContainer.transform.localScale = Vector3.one * m_lightConeTargetScale;
		}
	}

	public override GridRotation AutoAlignRotation(JointConnectionDirection target)
	{
		switch (target)
		{
		case JointConnectionDirection.Right:
			return GridRotation.Deg_90;
		case JointConnectionDirection.Up:
			return GridRotation.Deg_180;
		case JointConnectionDirection.Left:
			return GridRotation.Deg_270;
		case JointConnectionDirection.Down:
			return GridRotation.Deg_0;
		default:
			return GridRotation.Deg_0;
		}
	}

	public override void ChangeVisualConnections()
	{
		bool flag = base.contraption.CanConnectTo(this, BasePart.Rotate(Direction.Up, m_gridRotation));
		bool flag2 = base.contraption.CanConnectTo(this, BasePart.Rotate(Direction.Down, m_gridRotation));
		bool flag3 = base.contraption.CanConnectTo(this, BasePart.Rotate(Direction.Left, m_gridRotation));
		bool flag4 = base.contraption.CanConnectTo(this, BasePart.Rotate(Direction.Right, m_gridRotation));
		bool flag5 = base.contraption.CanConnectTo(this, BasePart.Rotate(Direction.UpLeft, m_gridRotation));
		bool flag6 = base.contraption.CanConnectTo(this, BasePart.Rotate(Direction.DownLeft, m_gridRotation));
		bool flag7 = base.contraption.CanConnectTo(this, BasePart.Rotate(Direction.UpRight, m_gridRotation));
		bool flag8 = base.contraption.CanConnectTo(this, BasePart.Rotate(Direction.DownRight, m_gridRotation));
		bool flag9 = m_gridRotation == GridRotation.Deg_135 || m_gridRotation == GridRotation.Deg_45 || m_gridRotation == GridRotation.Deg_225 || m_gridRotation == GridRotation.Deg_315;
		m_leftAttachment.SetActive(flag3 && !flag9);
		m_rightAttachment.SetActive(flag4 && !flag9);
		m_topAttachment.SetActive(flag && !flag9);
		m_bottomAttachment.SetActive((flag2 && !flag9) || (!flag && !flag3 && !flag4 && !flag9));
		m_bottomLeftAttachment.SetActive(flag6 && flag9);
		m_bottomRightAttachment.SetActive(flag8 && flag9);
		m_topLeftAttachment.SetActive(flag5 && flag9);
		m_topRightAttachment.SetActive(flag7 && flag9);
		if (!flag && !flag6 && !flag3 && !flag4 && !flag5 && !flag6 && !flag7 && !flag8)
		{
			m_bottomAttachment.SetActive(true);
		}
	}

	private void FixedUpdate()
	{
		if ((bool)base.contraption && m_lightConeContainer != null)
		{
			m_lightConeContainer.transform.localScale = Vector3.Lerp(m_lightConeContainer.transform.localScale, Vector3.forward + Vector3.up + Vector3.right * m_lightConeTargetScale, Time.deltaTime * 30f);
		}
	}

	public override bool CanBeEnabled()
	{
		return true;
	}

	public override bool HasOnOffToggle()
	{
		return true;
	}

	public override bool IsEnabled()
	{
		return activated;
	}

	public override bool IsIntegralPart()
	{
		return false;
	}

	public override bool IsPowered()
	{
		return false;
	}

	public override bool CanBeEnclosed()
	{
		return false;
	}

	public override void OnDetach()
	{
		base.OnDetach();
	}

	protected override void OnTouch()
	{
		Singleton<AudioManager>.Instance.SpawnOneShotEffect(WPFMonoBehaviour.gameData.commonAudioCollection.toggleLamp, base.transform.position);
		SetEnabled(!activated);
	}

	public override void SetEnabled(bool enabled)
	{
		activated = enabled;
		lightSource.isEnabled = activated;
		base.contraption.UpdateEngineStates(base.ConnectedComponent);
		m_lightConeTargetScale = ((!activated) ? 0.001f : 3f);
	}
}
