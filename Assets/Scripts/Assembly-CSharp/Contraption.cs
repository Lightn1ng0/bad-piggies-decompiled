using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Contraption : WPFMonoBehaviour
{
	protected struct JointConnectionStruct
	{
		public BasePart partA;

		public BasePart partB;

		public Joint joint;
	}

	private class ComponentSearchState
	{
		public Queue<BasePart> parts = new Queue<BasePart>();

		public Queue<BasePart> connectedParts = new Queue<BasePart>();

		public int componentIndex;

		public ConnectedComponent component;

		public List<ConnectedComponent> connectedComponents = new List<ConnectedComponent>();

		public int updatesUsed;

		public bool finished;

		public override string ToString()
		{
			return string.Format("ComponentSearchState: Finished = '{0}', Updates used = '{1}', Component index = '{2}'", finished, updatesUsed, componentIndex);
		}
	}

	private struct ConnectedComponent
	{
		public bool hasEngine;

		public bool hasGearbox;

		public Gearbox gearbox;

		public float enginePower;

		public float powerConsumption;

		public List<MotorWheel> motorWheels;

		public List<PoweredUmbrella> poweredUmbrellas;

		public int partCount;

		public float groundTouchTime;
	}

	public class PartPlacementInfo
	{
		public BasePart.PartType partType;

		public BasePart.Direction direction;

		public Vector3 averagePosition = Vector3.zero;

		public int count;

		public PartPlacementInfo(BasePart.PartType partType, BasePart.Direction direction, Vector3 averagePosition, int count)
		{
			this.partType = partType;
			this.direction = direction;
			this.averagePosition = averagePosition;
			this.count = count;
		}
	}

	private class PartOrder : IComparer<PartPlacementInfo>
	{
		public int Compare(PartPlacementInfo obj1, PartPlacementInfo obj2)
		{
			if (InGameFlightMenu.CombinedTypeForGadgetButtonOrdering(obj1.partType) == BasePart.PartType.Balloon || InGameFlightMenu.CombinedTypeForGadgetButtonOrdering(obj2.partType) == BasePart.PartType.Balloon)
			{
				return 0;
			}
			if (obj1.averagePosition.x < obj2.averagePosition.x)
			{
				return -1;
			}
			if (obj1.averagePosition.x > obj2.averagePosition.x)
			{
				return 1;
			}
			return 0;
		}
	}

	private class ConnectionSearchState
	{
		public Queue<int> components = new Queue<int>();

		public HashSet<int> visited = new HashSet<int>();
	}

	public BasePart m_cameraTarget;

	public BasePart m_pig;

	public int m_enginesAmount;

	protected List<BasePart> m_parts = new List<BasePart>();

	protected Dictionary<int, BasePart> m_partMap = new Dictionary<int, BasePart>();

	protected List<BasePart> m_integralParts = new List<BasePart>();

	protected Dictionary<Rigidbody, Vector3> m_rigidbodyVelocityMap = new Dictionary<Rigidbody, Vector3>();

	protected Camera m_gameCamera;

	protected bool m_running;

	protected List<JointConnectionStruct> m_jointMap = new List<JointConnectionStruct>();

	protected SuperGlueVisualization m_glueVisualization;

	private float m_enginePowerFactor = 1f;

	private ContraptionDataset m_contraptionDataSet;

	private List<Rope> m_ropes = new List<Rope>();

	private float m_powerConsumption;

	private float m_stopTimer;

	private List<ConnectedComponent> m_connectedComponents = new List<ConnectedComponent>();

	private List<int> m_componentsConnectedByRope = new List<int>();

	private Dictionary<BasePart.PartType, int[]> m_oneShotPartAmount = new Dictionary<BasePart.PartType, int[]>();

	private Dictionary<BasePart.PartType, int[]> m_poweredPartAmount = new Dictionary<BasePart.PartType, int[]>();

	private Dictionary<BasePart.PartType, int[]> m_pushablePartAmount = new Dictionary<BasePart.PartType, int[]>();

	private int m_droppedSandbagLayer;

	private bool m_broken;

	private List<PartPlacementInfo> m_partPlacements = new List<PartPlacementInfo>();

	private int m_staticPartCount;

	private ComponentSearchState m_componentSearchState;

	private ConnectionSearchState m_connectionSearchState = new ConnectionSearchState();

	[SerializeField]
	[HideInInspector]
	private bool m_hasSuperMagnet;

	[SerializeField]
	[HideInInspector]
	private bool m_hasSuperGlue;

	[SerializeField]
	[HideInInspector]
	private bool m_hasTurboCharge;

	[SerializeField]
	[HideInInspector]
	private bool m_hasNightVision;

	private GameObject nightVisionGogglesPrefab;

	private GameObject nightVisionGoggles;

	private bool m_contraptionTouchingGround;

	private Dictionary<EntityId, bool> m_contraptionHangingFromHook = new Dictionary<EntityId, bool>();

	private int m_numberOfSwings;

	private string m_hashKey = string.Empty;

	protected float m_timeLastCollided;

	private bool m_lastValidation;

	private bool m_isValidationRequired = true;

	public ContraptionDataset DataSet
	{
		get
		{
			return m_contraptionDataSet;
		}
	}

	public List<BasePart> Parts
	{
		get
		{
			return m_parts;
		}
	}

	public bool HasSuperMagnet
	{
		get
		{
			return m_hasSuperMagnet;
		}
		set
		{
			if (m_hasSuperMagnet == value)
			{
				return;
			}
			m_hasSuperMagnet = value;
			if (m_hasSuperMagnet)
			{
				Singleton<AudioManager>.Instance.Play2dEffect(WPFMonoBehaviour.gameData.commonAudioCollection.SuperMagnetApplied);
			}
			foreach (BasePart part in m_parts)
			{
				if (part.m_partType == BasePart.PartType.Pig)
				{
					SuperMagnet component = part.GetComponent<SuperMagnet>();
					if (m_hasSuperMagnet && component == null)
					{
						part.gameObject.AddComponent<SuperMagnet>();
					}
					else if (!m_hasSuperMagnet && component != null)
					{
						UnityEngine.Object.Destroy(component);
					}
				}
			}
		}
	}

	public bool HasNightVision
	{
		get
		{
			return m_hasNightVision;
		}
		set
		{
			if (m_hasNightVision != value)
			{
				m_hasNightVision = value;
				if (m_hasNightVision)
				{
					Singleton<AudioManager>.Instance.Play2dEffect(WPFMonoBehaviour.gameData.commonAudioCollection.toggleNightVision);
				}
				ApplyNightVisionGoggles();
			}
		}
	}

	public bool HasSuperGlue
	{
		get
		{
			return m_hasSuperGlue;
		}
	}

	public bool HasAlienGlue
	{
		get
		{
			SuperGlueVisualization component = GetComponent<SuperGlueVisualization>();
			if ((bool)component && m_hasSuperGlue)
			{
				return component.CurrentGlue == Glue.Type.Alien;
			}
			return false;
		}
	}

	public bool HasRegularGlue
	{
		get
		{
			SuperGlueVisualization component = GetComponent<SuperGlueVisualization>();
			if ((bool)component && m_hasSuperGlue)
			{
				return component.CurrentGlue == Glue.Type.Regular;
			}
			return false;
		}
	}

	protected SuperGlueVisualization GlueVisualization
	{
		get
		{
			if (m_glueVisualization == null)
			{
				m_glueVisualization = GetComponent<SuperGlueVisualization>();
			}
			return m_glueVisualization;
		}
		private set
		{
			m_glueVisualization = value;
		}
	}

	public bool HasTurboCharge
	{
		get
		{
			return m_hasTurboCharge;
		}
		set
		{
			if (m_hasTurboCharge != value)
			{
				m_hasTurboCharge = value;
				if (m_hasTurboCharge)
				{
					ApplyTurboCharge();
				}
				else
				{
					ResetTurboCharge();
				}
			}
		}
	}

	public bool HasGluedParts
	{
		get
		{
			if (m_hasSuperGlue)
			{
				return SuperGlueVisualization.ContraptionHasGluedParts(this);
			}
			return false;
		}
	}

	public bool IsRunning
	{
		get
		{
			return m_running;
		}
	}

	public bool HasEngine
	{
		get
		{
			return m_enginesAmount > 0;
		}
	}

	public List<PartPlacementInfo> PartPlacements
	{
		get
		{
			return m_partPlacements;
		}
	}

	public float PowerConsumption
	{
		get
		{
			return m_powerConsumption;
		}
	}

	public bool ConnectedToGearbox(BasePart part)
	{
		int connectedComponent = part.ConnectedComponent;
		return m_connectedComponents[connectedComponent].hasGearbox;
	}

	public Gearbox GetGearbox(BasePart part)
	{
		int connectedComponent = part.ConnectedComponent;
		return m_connectedComponents[connectedComponent].gearbox;
	}

	public void SetCameraTarget(BasePart target)
	{
		m_cameraTarget = target;
	}

	public void SetBroken()
	{
		m_broken = true;
	}

	public void ChangeOneShotPartAmount(BasePart.PartType type, BasePart.Direction direction, int change)
	{
		int[] value;
		if (m_oneShotPartAmount.TryGetValue(type, out value))
		{
			value[(int)direction] += change;
		}
		else if (change > 0)
		{
			value = new int[8];
			value[(int)direction] = change;
			m_oneShotPartAmount[type] = value;
		}
	}

	private static byte[] GetBytesFromString(string str)
	{
		byte[] array = new byte[str.Length * 2];
		Buffer.BlockCopy(str.ToCharArray(), 0, array, 0, array.Length);
		return array;
	}

	public string GetContraptionID()
	{
		string text = string.Empty;
		foreach (BasePart part in m_parts)
		{
			string text2 = text;
			text = string.Concat(text2, part.m_coordX, ",", part.m_coordY, ",", part.m_partType, ",", part.IsFlipped());
		}
		m_hashKey = text;
		return m_hashKey;
	}

	public void ChangePoweredPartAmount(BasePart.PartType type, BasePart.Direction direction, int change)
	{
		int[] value;
		if (m_poweredPartAmount.TryGetValue(type, out value))
		{
			value[(int)direction] += change;
		}
		else if (change > 0)
		{
			value = new int[8];
			value[(int)direction] = change;
			m_poweredPartAmount[type] = value;
		}
	}

	public void ChangePushablePartAmount(BasePart.PartType type, BasePart.Direction direction, int change)
	{
		int[] value;
		if (m_pushablePartAmount.TryGetValue(type, out value))
		{
			value[(int)direction] += change;
		}
		else if (change > 0)
		{
			value = new int[8];
			value[(int)direction] = change;
			m_pushablePartAmount[type] = value;
		}
	}

	public bool HasActiveParts(BasePart.PartType type, BasePart.Direction direction)
	{
		return HasOneShotParts(type, direction) || HasPoweredParts(type, direction) || HasPushableParts(type, direction);
	}

	public bool HasOneShotParts(BasePart.PartType type, BasePart.Direction direction)
	{
		int[] value;
		if (m_oneShotPartAmount.TryGetValue(type, out value))
		{
			return value[(int)direction] > 0;
		}
		return false;
	}

	public bool HasPoweredParts(BasePart.PartType type, BasePart.Direction direction)
	{
		int[] value;
		if (m_poweredPartAmount.TryGetValue(type, out value))
		{
			return value[(int)direction] > 0;
		}
		return false;
	}

	public bool HasPushableParts(BasePart.PartType type, BasePart.Direction direction)
	{
		int[] value;
		if (m_pushablePartAmount.TryGetValue(type, out value))
		{
			return value[(int)direction] > 0;
		}
		return false;
	}

	public bool IsMovementStopped()
	{
		return m_stopTimer > 0.5f;
	}

	public bool HasPart(BasePart.PartType type)
	{
		for (int i = 0; i < m_parts.Count; i++)
		{
			if (m_parts[i].m_partType == type)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasPart(BasePart.PartType type, BasePart.PartTier tier)
	{
		for (int i = 0; i < m_parts.Count; i++)
		{
			if (m_parts[i].m_partType == type && m_parts[i].m_partTier == tier)
			{
				return true;
			}
		}
		return false;
	}

	public int GetPartCount(BasePart.PartType type)
	{
		int num = 0;
		for (int i = 0; i < m_parts.Count; i++)
		{
			if (m_parts[i].m_partType == type)
			{
				num++;
			}
		}
		return num;
	}

	public bool IsBroken()
	{
		return m_broken;
	}

	public void SetGroundTouchTime(BasePart part)
	{
		int connectedComponent = part.ConnectedComponent;
		if (connectedComponent >= 0 && connectedComponent < m_connectedComponents.Count)
		{
			ConnectedComponent value = m_connectedComponents[connectedComponent];
			value.groundTouchTime = Time.time;
			m_connectedComponents[connectedComponent] = value;
		}
	}

	public float GetGroundTouchTime(int componentIndex)
	{
		if (componentIndex >= 0 && componentIndex < m_connectedComponents.Count)
		{
			return m_connectedComponents[componentIndex].groundTouchTime;
		}
		return 0f;
	}

	public float GetEnginePowerFactor(BasePart part)
	{
		int connectedComponent = part.ConnectedComponent;
		if (connectedComponent >= 0 && connectedComponent < m_connectedComponents.Count)
		{
			ConnectedComponent connectedComponent2 = m_connectedComponents[connectedComponent];
			float num = 0f;
			float num2 = connectedComponent2.powerConsumption;
			for (int i = 0; i < connectedComponent2.motorWheels.Count; i++)
			{
				MotorWheel motorWheel = connectedComponent2.motorWheels[i];
				if (!motorWheel.HasContact)
				{
					num2 -= 0.9f * motorWheel.m_powerConsumption;
				}
			}
			if (num2 > 1f)
			{
				num = Mathf.Min(connectedComponent2.enginePower / num2, 10f);
			}
			else if (connectedComponent2.enginePower > 0f)
			{
				num = 1f;
			}
			if (num > 1f)
			{
				return Mathf.Pow(num, 0.585f);
			}
			return Mathf.Pow(num, 0.75f);
		}
		return 0f;
	}

	public void AddRuntimePart(BasePart part)
	{
		m_parts.Add(part);
	}

	private void Awake()
	{
		m_contraptionDataSet = new ContraptionDataset();
		m_gameCamera = Camera.main;
		m_droppedSandbagLayer = LayerMask.NameToLayer("DroppedSandbag");
		nightVisionGogglesPrefab = Resources.Load<GameObject>("Prefabs/NightVisionGoggles");
	}

	public int NumOfIntegralParts()
	{
		return m_integralParts.Count;
	}

	public int DynamicPartCount()
	{
		return m_parts.Count - m_staticPartCount;
	}

	public void IncreaseStaticPartCount()
	{
		m_staticPartCount++;
	}

	public BasePart FindPig()
	{
		return FindPart(BasePart.PartType.Pig);
	}

	public BasePart FindPart(BasePart.PartType type)
	{
		for (int i = 0; i < m_parts.Count; i++)
		{
			if (!(m_parts[i] == null) && m_parts[i].m_partType == type)
			{
				return m_parts[i];
			}
		}
		return null;
	}

	public static void AddToBoundingBox(ref Rect box, Vector2 min, Vector2 max)
	{
		if (min.x < box.xMin)
		{
			box.xMin = min.x;
		}
		if (min.y < box.yMin)
		{
			box.yMin = min.y;
		}
		if (max.x > box.xMax)
		{
			box.xMax = max.x;
		}
		if (max.y > box.yMax)
		{
			box.yMax = max.y;
		}
	}

	public Rect BoundingBox()
	{
		if ((bool)m_pig && m_cameraTarget == m_pig)
		{
			Vector3 position = m_pig.transform.position;
			Rect box = new Rect(position.x, position.y, 0f, 0f);
			for (int i = 0; i < m_parts.Count; i++)
			{
				BasePart basePart = m_parts[i];
				if ((bool)basePart && basePart.m_partType != BasePart.PartType.Rope && m_componentsConnectedByRope.Contains(basePart.ConnectedComponent) && basePart.m_partType != BasePart.PartType.Spring)
				{
					Vector3 position2 = basePart.transform.position;
					Vector2 min = new Vector2(position2.x - 0.5f, position2.y - 0.5f);
					Vector2 max = new Vector2(position2.x + 0.5f, position2.y + 0.5f);
					AddToBoundingBox(ref box, min, max);
				}
			}
			return box;
		}
		if ((bool)m_cameraTarget)
		{
			Rect result = new Rect(m_cameraTarget.transform.position.x - 0.5f, m_cameraTarget.transform.position.y - 0.5f, 1f, 1f);
			return result;
		}
		return default(Rect);
	}

	public bool CanConnectTo(BasePart part1, BasePart part2, BasePart.Direction direction)
	{
		if (part1 != null && part2 != null)
		{
			if (!part1.CanConnectTo(direction))
			{
				return false;
			}
			if (!part2.CanConnectTo(BasePart.InverseDirection(direction)))
			{
				return false;
			}
			if (part2.m_jointConnectionType != BasePart.JointConnectionType.None && (part2.m_jointConnectionType == BasePart.JointConnectionType.Source || part1.m_jointConnectionType == BasePart.JointConnectionType.Source))
			{
				return true;
			}
			if ((direction == BasePart.Direction.Down || direction == BasePart.Direction.Up) && (part1.m_partType == BasePart.PartType.Wings || part1.m_partType == BasePart.PartType.MetalWing) && (part2.m_partType == BasePart.PartType.Wings || part2.m_partType == BasePart.PartType.MetalWing))
			{
				return true;
			}
		}
		return false;
	}

	public bool CanConnectTo(BasePart part, BasePart.JointConnectionDirection direction)
	{
		switch (direction)
		{
		case BasePart.JointConnectionDirection.Any:
			return true;
		case BasePart.JointConnectionDirection.LeftAndRight:
			return CanConnectTo(part, BasePart.Direction.Left) || CanConnectTo(part, BasePart.Direction.Right);
		case BasePart.JointConnectionDirection.UpAndDown:
			return CanConnectTo(part, BasePart.Direction.Up) || CanConnectTo(part, BasePart.Direction.Down);
		default:
			return CanConnectTo(part, BasePart.ConvertDirection(direction));
		}
	}

	public bool CanConnectTo(BasePart part, BasePart.Direction direction)
	{
		int coordX = part.m_coordX;
		int coordY = part.m_coordY;
		switch (direction)
		{
		case BasePart.Direction.Up:
		{
			BasePart part2 = FindPartAt(coordX, coordY + 1);
			return CanConnectTo(part, part2, direction);
		}
		case BasePart.Direction.Down:
		{
			BasePart part2 = FindPartAt(coordX, coordY - 1);
			return CanConnectTo(part, part2, direction);
		}
		case BasePart.Direction.Left:
		{
			BasePart part2 = FindPartAt(coordX - 1, coordY);
			return CanConnectTo(part, part2, direction);
		}
		case BasePart.Direction.Right:
		{
			BasePart part2 = FindPartAt(coordX + 1, coordY);
			return CanConnectTo(part, part2, direction);
		}
		default:
			return false;
		}
	}

	public BasePart GetPartAt(BasePart part, BasePart.Direction direction)
	{
		int coordX = part.m_coordX;
		int coordY = part.m_coordY;
		switch (direction)
		{
		case BasePart.Direction.Up:
			return FindPartAt(coordX, coordY + 1);
		case BasePart.Direction.Down:
			return FindPartAt(coordX, coordY - 1);
		case BasePart.Direction.Left:
			return FindPartAt(coordX - 1, coordY);
		case BasePart.Direction.Right:
			return FindPartAt(coordX + 1, coordY);
		default:
			return null;
		}
	}

	public void StartContraption()
	{
		m_broken = false;
		base.rigidbody.isKinematic = false;
		base.rigidbody.useGravity = false;
		base.rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
		m_stopTimer = 0f;
		m_parts = new List<BasePart>(GetComponentsInChildren<BasePart>());
		m_ropes.Clear();
		m_powerConsumption = 0f;
		m_enginesAmount = 0;
		if (m_hasTurboCharge)
		{
			m_enginePowerFactor = WPFMonoBehaviour.gameData.m_turboChargePowerFactor;
		}
		foreach (BasePart part in m_parts)
		{
			Vector3 localPosition = part.transform.localPosition;
			int x = Mathf.RoundToInt(localPosition.x);
			int y = Mathf.RoundToInt(localPosition.y);
			SetPartPos(x, y, part);
			if ((bool)part.enclosedInto)
			{
				SetPartPos(x, y, part.enclosedInto);
			}
			if (part.IsIntegralPart())
			{
				m_integralParts.Add(part);
			}
			part.gameObject.tag = "Contraption";
			foreach (Transform item in part.transform)
			{
				item.gameObject.tag = "Contraption";
			}
			if (part.m_partType == BasePart.PartType.Pig)
			{
				m_cameraTarget = part;
				m_pig = part;
			}
			m_powerConsumption += part.m_powerConsumption;
		}
		foreach (BasePart part2 in m_parts)
		{
			int coordX = part2.m_coordX;
			int coordY = part2.m_coordY;
			m_contraptionDataSet.AddPart(coordX, coordY, (int)part2.m_partType, part2.customPartIndex, part2.m_gridRotation, part2.m_flipped);
			part2.contraption = this;
			part2.EnsureRigidbody();
			if (part2.m_jointConnectionType != BasePart.JointConnectionType.None)
			{
				BasePart basePart = FindPartAt(coordX + 1, coordY);
				BasePart basePart2 = FindPartAt(coordX, coordY - 1);
				if (basePart != null)
				{
					basePart.contraption = this;
				}
				if (basePart2 != null)
				{
					basePart2.contraption = this;
				}
				if (CanConnectTo(part2, basePart, BasePart.Direction.Right))
				{
					if (part2.GetCustomJointConnectionDirection() == BasePart.JointConnectionDirection.Right || part2.GetCustomJointConnectionDirection() == BasePart.JointConnectionDirection.LeftAndRight)
					{
						AddCustomConnectionBetweenParts(part2, basePart);
					}
					else if (basePart.GetCustomJointConnectionDirection() == BasePart.JointConnectionDirection.Left || basePart.GetCustomJointConnectionDirection() == BasePart.JointConnectionDirection.LeftAndRight)
					{
						AddCustomConnectionBetweenParts(basePart, part2);
					}
					else
					{
						AddFixedJoint(part2, basePart);
					}
				}
				if (CanConnectTo(part2, basePart2, BasePart.Direction.Down))
				{
					if (part2.GetCustomJointConnectionDirection() == BasePart.JointConnectionDirection.Down || part2.GetCustomJointConnectionDirection() == BasePart.JointConnectionDirection.UpAndDown)
					{
						AddCustomConnectionBetweenParts(part2, basePart2);
					}
					else if (basePart2.GetCustomJointConnectionDirection() == BasePart.JointConnectionDirection.Up || basePart2.GetCustomJointConnectionDirection() == BasePart.JointConnectionDirection.UpAndDown)
					{
						AddCustomConnectionBetweenParts(basePart2, part2);
					}
					else
					{
						AddFixedJoint(part2, basePart2);
					}
				}
				if (part2.m_partType == BasePart.PartType.Rope)
				{
					BasePart.JointConnectionDirection customJointConnectionDirection = part2.GetCustomJointConnectionDirection();
					BasePart basePart3;
					BasePart basePart4;
					if (customJointConnectionDirection == BasePart.JointConnectionDirection.LeftAndRight)
					{
						basePart3 = FindPartAt(coordX - 1, coordY);
						basePart4 = FindPartAt(coordX + 1, coordY);
					}
					else
					{
						basePart3 = FindPartAt(coordX, coordY + 1);
						basePart4 = FindPartAt(coordX, coordY - 1);
					}
					if ((bool)basePart3 && (bool)basePart3.GetComponent<Rope>() && basePart3.GetComponent<Rope>().m_gridRotation != part2.m_gridRotation)
					{
						basePart3 = null;
					}
					if ((bool)basePart4 && (bool)basePart4.GetComponent<Rope>() && basePart4.GetComponent<Rope>().m_gridRotation != part2.m_gridRotation)
					{
						basePart4 = null;
					}
					if ((bool)basePart3 && !basePart3.GetComponent<Rope>() && !basePart3.GetComponent<Frame>() && !basePart3.GetComponent<Kicker>())
					{
						basePart3 = null;
					}
					if ((bool)basePart4 && !basePart4.GetComponent<Rope>() && !basePart4.GetComponent<Frame>() && !basePart4.GetComponent<Kicker>())
					{
						basePart4 = null;
					}
					if ((bool)basePart3)
					{
						basePart3.EnsureRigidbody();
					}
					if ((bool)basePart4)
					{
						basePart4.EnsureRigidbody();
					}
					part2.GetComponent<Rope>().Create(basePart3, basePart4);
					m_ropes.Add(part2.GetComponent<Rope>());
				}
			}
			if (part2.m_partType == BasePart.PartType.Spring)
			{
				BasePart.Direction direction = BasePart.ConvertDirection(part2.GetCustomJointConnectionDirection());
				BasePart partAt = GetPartAt(part2, direction);
				if (!partAt || !CanConnectTo(part2, partAt, direction))
				{
					part2.GetComponent<Spring>().CreateSpringBody(direction);
				}
			}
			if (part2.m_partType == BasePart.PartType.Pig && (bool)WPFMonoBehaviour.levelManager && WPFMonoBehaviour.levelManager.m_disablePigCollisions && part2.m_enclosedInto != null)
			{
				part2.gameObject.layer = LayerMask.NameToLayer("NonCollidingPart");
			}
			if (part2.m_partType != BasePart.PartType.KingPig && part2.m_partType != BasePart.PartType.GoldenPig)
			{
				continue;
			}
			for (int i = 0; i <= 1; i++)
			{
				for (int j = -2; j <= 2; j += 4)
				{
					BasePart basePart5 = FindPartAt(coordX + j, coordY + i);
					if ((bool)basePart5 && (basePart5.m_partType == BasePart.PartType.Wings || basePart5.m_partType == BasePart.PartType.MetalWing))
					{
						basePart5.EnsureRigidbody();
						if ((bool)basePart5.collider)
						{
							Physics.IgnoreCollision(part2.collider, basePart5.collider);
						}
					}
				}
				for (int k = -1; k <= 1; k++)
				{
					if (k == 0 && i == 0)
					{
						continue;
					}
					BasePart basePart6 = FindPartAt(coordX + k, coordY + i);
					if (!basePart6)
					{
						continue;
					}
					if (basePart6.m_partType == BasePart.PartType.WoodenFrame || basePart6.m_partType == BasePart.PartType.MetalFrame)
					{
						basePart6.EnsureRigidbody();
						if (i == 0)
						{
							AddFixedJoint(part2, basePart6);
						}
						else
						{
							Physics.IgnoreCollision(part2.collider, basePart6.collider);
						}
					}
					else if (basePart6.m_partType == BasePart.PartType.Spring)
					{
						basePart6.EnsureRigidbody();
						if ((bool)basePart6.collider)
						{
							Physics.IgnoreCollision(part2.collider, basePart6.collider);
						}
					}
				}
			}
		}
		for (int l = 0; l < m_parts.Count; l++)
		{
			BasePart basePart7 = m_parts[l];
			basePart7.contraption = this;
			basePart7.enabled = true;
			basePart7.Initialize();
		}
		FindConnectedComponents();
		CalculatePartPlacement();
		InitializeEngines();
		CountActiveParts();
		if (m_hasSuperGlue)
		{
			MakeUnbreakable();
		}
		for (int m = 0; m < m_parts.Count; m++)
		{
			BasePart basePart8 = m_parts[m];
			basePart8.PostInitialize();
		}
		int[] value;
		if (m_oneShotPartAmount.TryGetValue(BasePart.PartType.Balloon, out value))
		{
			int num = value[0];
			if (num > 0)
			{
				for (int n = 0; n < m_parts.Count; n++)
				{
					BasePart basePart9 = m_parts[n];
					if (basePart9.m_partType == BasePart.PartType.Balloon)
					{
						basePart9.GetComponent<Balloon>().ConfigureExtraBalanceJoint(1f / (float)num);
					}
				}
			}
		}
		m_running = true;
	}

	public void SaveContraption(string gameProgressNameForCurrentContraption, string currentContraptionName)
	{
		GameProgress.SetInt(gameProgressNameForCurrentContraption, 1);
		WPFPrefs.SaveContraptionDataset(currentContraptionName, m_contraptionDataSet);
		GameProgress.Save();
	}

	private void AddCustomConnectionBetweenParts(BasePart part1, BasePart part2)
	{
		part2.EnsureRigidbody();
		Joint joint = part1.CustomConnectToPart(part2);
		AddJointToMap(part1, part2, joint);
	}

	public void CalculatePartPlacement()
	{
		m_partPlacements.Clear();
		for (int i = 0; i < m_parts.Count; i++)
		{
			BasePart part = m_parts[i];
			AddPartPlacement(part);
		}
		foreach (PartPlacementInfo partPlacement in m_partPlacements)
		{
			partPlacement.averagePosition /= (float)partPlacement.count;
		}
		m_partPlacements.Sort(new PartOrder());
	}

	private void AddPartPlacement(BasePart part)
	{
		BasePart.PartType partType = InGameFlightMenu.CombinedTypeForGadgetButtonOrdering(part.m_partType);
		foreach (PartPlacementInfo partPlacement in m_partPlacements)
		{
			if (partPlacement.partType == partType && partPlacement.direction == part.EffectDirection())
			{
				partPlacement.averagePosition += part.transform.position;
				partPlacement.count++;
				return;
			}
		}
		m_partPlacements.Add(new PartPlacementInfo(partType, part.EffectDirection(), part.transform.position, 1));
	}

	public int EnginePoweredPartTypeCount()
	{
		int num = 0;
		foreach (KeyValuePair<BasePart.PartType, int[]> item in m_poweredPartAmount)
		{
			if (item.Key != BasePart.PartType.Bellows)
			{
				if (item.Value[0] > 0)
				{
					num++;
				}
				if (item.Value[1] > 0)
				{
					num++;
				}
				if (item.Value[2] > 0)
				{
					num++;
				}
				if (item.Value[3] > 0)
				{
					num++;
				}
			}
		}
		return num;
	}

	public void CountActiveParts()
	{
		foreach (KeyValuePair<BasePart.PartType, int[]> item in m_poweredPartAmount)
		{
			item.Value[0] = 0;
			item.Value[1] = 0;
			item.Value[2] = 0;
			item.Value[3] = 0;
			item.Value[4] = 0;
			item.Value[5] = 0;
			item.Value[6] = 0;
			item.Value[7] = 0;
		}
		foreach (KeyValuePair<BasePart.PartType, int[]> item2 in m_pushablePartAmount)
		{
			item2.Value[0] = 0;
			item2.Value[1] = 0;
			item2.Value[2] = 0;
			item2.Value[3] = 0;
			item2.Value[4] = 0;
			item2.Value[5] = 0;
			item2.Value[6] = 0;
			item2.Value[7] = 0;
		}
		foreach (BasePart part in m_parts)
		{
			if (part.CanBeEnabled() && !part.IsEngine())
			{
				if (part.IsPowered())
				{
					ChangePoweredPartAmount(part.m_partType, part.EffectDirection(), 1);
				}
				else
				{
					ChangePushablePartAmount(part.m_partType, part.EffectDirection(), 1);
				}
			}
		}
	}

	public bool SomePoweredPartsEnabled()
	{
		for (int i = 0; i < m_parts.Count; i++)
		{
			if (m_parts[i].m_powerConsumption > 0f && m_parts[i].IsEnabled())
			{
				return true;
			}
		}
		return false;
	}

	public bool AllPoweredPartsEnabled()
	{
		bool result = false;
		for (int i = 0; i < m_parts.Count; i++)
		{
			if (m_parts[i].m_powerConsumption > 0f)
			{
				if (!m_parts[i].IsEnabled() && m_parts[i].CanBeEnabled())
				{
					return false;
				}
				result = true;
			}
		}
		return result;
	}

	public bool AnyPartsEnabled(BasePart.PartType type, BasePart.Direction direction)
	{
		for (int i = 0; i < m_parts.Count; i++)
		{
			if (m_parts[i].m_partType == type && m_parts[i].EffectDirection() == direction && m_parts[i].IsEnabled())
			{
				return true;
			}
		}
		return false;
	}

	public bool AnyPartsEnabled(BasePart.PartType type, BasePart.PartTier tier, BasePart.Direction direction)
	{
		for (int i = 0; i < m_parts.Count; i++)
		{
			if (m_parts[i].m_partType == type && m_parts[i].m_partTier == tier && m_parts[i].EffectDirection() == direction && m_parts[i].IsEnabled())
			{
				return true;
			}
		}
		return false;
	}

	public void ActivatePartType(BasePart.PartType type, BasePart.Direction direction)
	{
		if (type == BasePart.PartType.Engine)
		{
			ActivateAllPoweredParts();
			return;
		}
		if (type == BasePart.PartType.Balloon || type == BasePart.PartType.Sandbag)
		{
			ActivateOnePartOfType(type);
			return;
		}
		int num = 0;
		foreach (BasePart part in m_parts)
		{
			if (part.m_partType == type && part.EffectDirection() == direction && !part.IsEnabled() && part.CanBeEnabled() && part.HasOnOffToggle())
			{
				num++;
			}
		}
		bool startAll = num > 0;
		ActivateParts((BasePart part) => part.m_partType == type && part.EffectDirection() == direction && (startAll != part.IsEnabled() || !part.HasOnOffToggle()));
	}

	public void ActivateParts(Func<BasePart, bool> predicate)
	{
		foreach (BasePart item in new List<BasePart>(m_parts))
		{
			if ((bool)item && predicate(item))
			{
				item.ProcessTouch();
			}
		}
	}

	private void ActivateOnePartOfType(BasePart.PartType type)
	{
		Vector3 zero = Vector3.zero;
		float num = 0f;
		foreach (BasePart part in m_parts)
		{
			if (part != null && part.ConnectedComponent == m_pig.ConnectedComponent)
			{
				zero += part.transform.position;
				num += 1f;
			}
		}
		if (num > 0f)
		{
			zero /= num;
		}
		float num2 = 0f;
		BasePart basePart = null;
		foreach (BasePart part2 in m_parts)
		{
			if ((bool)part2 && part2.m_partType == type && (part2.m_partType != BasePart.PartType.Sandbag || part2.GetComponent<Sandbag>().IsAttached()))
			{
				float num3 = Vector3.Distance(part2.transform.position, zero);
				if (num3 > num2)
				{
					num2 = num3;
					basePart = part2;
				}
			}
		}
		if ((bool)basePart)
		{
			basePart.ProcessTouch();
		}
	}

	public void ActivateAllPoweredParts()
	{
		int num = 0;
		foreach (BasePart part in m_parts)
		{
			if (part.CanBeEnabled() && !part.IsEnabled() && part.IsPowered())
			{
				num++;
			}
		}
		bool flag = num > 0;
		foreach (BasePart part2 in m_parts)
		{
			if (!part2.CanBeEnabled() || !part2.IsPowered())
			{
				continue;
			}
			if (flag)
			{
				if (!part2.IsEnabled())
				{
					part2.SetEnabled(true);
				}
			}
			else if (part2.IsEnabled())
			{
				part2.SetEnabled(false);
			}
		}
	}

	public void TurnOffAllPoweredParts()
	{
		for (int i = 0; i < m_parts.Count; i++)
		{
			if (!(m_parts[i] == null) && (m_parts[i].IsPowered() || m_parts[i].IsEngine()) && m_parts[i].IsEnabled())
			{
				m_parts[i].SetEnabled(false);
			}
		}
	}

	public int ActivateAllPoweredParts(int connectedComponent)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < m_parts.Count; i++)
		{
			if (m_parts[i].ConnectedComponent == connectedComponent && m_parts[i].CanBeEnabled() && !m_parts[i].IsEnabled() && m_parts[i].IsPowered())
			{
				num2++;
			}
		}
		bool flag = num2 > 0;
		for (int j = 0; j < m_parts.Count; j++)
		{
			if (m_parts[j].ConnectedComponent != connectedComponent || !m_parts[j].CanBeEnabled() || !m_parts[j].IsPowered())
			{
				continue;
			}
			num++;
			if (flag)
			{
				if (!m_parts[j].IsEnabled())
				{
					m_parts[j].SetEnabled(true);
				}
			}
			else if (m_parts[j].IsEnabled())
			{
				m_parts[j].SetEnabled(false);
			}
		}
		return num;
	}

	public void UpdateEngineStates(int connectedComponent)
	{
		int num = 0;
		for (int i = 0; i < m_parts.Count; i++)
		{
			BasePart basePart = m_parts[i];
			if (basePart.ConnectedComponent == connectedComponent && basePart.CanBeEnabled() && basePart.IsEnabled() && basePart.IsPowered())
			{
				num++;
			}
		}
		EnableComponentEngines(connectedComponent, num > 0);
	}

	private void EnableComponentEngines(int connectedComponent, bool enable)
	{
		for (int i = 0; i < m_parts.Count; i++)
		{
			BasePart basePart = m_parts[i];
			if (basePart.IsEngine() && basePart.ConnectedComponent == connectedComponent)
			{
				basePart.SetEnabled(enable);
			}
		}
	}

	public void FindComponentsConnectedByRope()
	{
		m_componentsConnectedByRope.Clear();
		if (m_ropes.Count != 0 || (bool)m_pig)
		{
			Queue<int> components = m_connectionSearchState.components;
			HashSet<int> visited = m_connectionSearchState.visited;
			components.Clear();
			visited.Clear();
			components.Enqueue(m_pig.ConnectedComponent);
			while (components.Count > 0)
			{
				int num = components.Dequeue();
				m_componentsConnectedByRope.Add(num);
				visited.Add(num);
				FindRopeConnections(num, ref components, visited);
			}
		}
	}

	public bool IsConnectedTo(BasePart part1, Collider collider1, BasePart part2)
	{
		if (!part1 || !part2)
		{
			return false;
		}
		if (part1.m_partType == BasePart.PartType.Rope)
		{
			Rope component = part1.GetComponent<Rope>();
			if (component.IsCut())
			{
				if (component.IsLeftPart(base.collider))
				{
					if ((bool)component.LeftPart)
					{
						return IsConnectedTo(component.LeftPart, part2);
					}
				}
				else if ((bool)component.RightPart)
				{
					return IsConnectedTo(component.RightPart, part2);
				}
				return false;
			}
			if ((bool)component.LeftPart)
			{
				return IsConnectedTo(component.LeftPart, part2);
			}
			if ((bool)component.RightPart)
			{
				return IsConnectedTo(component.RightPart, part2);
			}
			return false;
		}
		return IsConnectedTo(part1, part2);
	}

	public bool IsConnectedTo(BasePart part1, BasePart part2)
	{
		Queue<int> components = m_connectionSearchState.components;
		HashSet<int> visited = m_connectionSearchState.visited;
		components.Clear();
		visited.Clear();
		components.Enqueue(part1.ConnectedComponent);
		while (components.Count > 0)
		{
			int num = components.Dequeue();
			if (num == part2.ConnectedComponent)
			{
				return true;
			}
			visited.Add(num);
			FindRopeConnections(num, ref components, visited);
		}
		return false;
	}

	public bool IsConnectedToPig(BasePart part, Collider collider = null)
	{
		if (!part)
		{
			return false;
		}
		if (part.m_partType == BasePart.PartType.Rope)
		{
			Rope component = part.GetComponent<Rope>();
			if (component.IsCut())
			{
				if (component.IsLeftPart(collider))
				{
					if ((bool)component.LeftPart)
					{
						return m_componentsConnectedByRope.Contains(component.LeftPart.ConnectedComponent);
					}
				}
				else if ((bool)component.RightPart)
				{
					return m_componentsConnectedByRope.Contains(component.RightPart.ConnectedComponent);
				}
				return false;
			}
			if ((bool)component.LeftPart)
			{
				return m_componentsConnectedByRope.Contains(component.LeftPart.ConnectedComponent);
			}
			if ((bool)component.RightPart)
			{
				return m_componentsConnectedByRope.Contains(component.RightPart.ConnectedComponent);
			}
			return false;
		}
		return m_componentsConnectedByRope.Contains(part.ConnectedComponent);
	}

	private void FindRopeConnections(int component, ref Queue<int> components, HashSet<int> ignoreList)
	{
		for (int i = 0; i < m_ropes.Count; i++)
		{
			Rope rope = m_ropes[i];
			if (!rope || rope.IsCut())
			{
				continue;
			}
			if ((bool)rope.LeftPart && (bool)rope.RightPart)
			{
				if (rope.LeftPart.ConnectedComponent == component)
				{
					if (!ignoreList.Contains(rope.RightPart.ConnectedComponent))
					{
						components.Enqueue(rope.RightPart.ConnectedComponent);
					}
				}
				else if (rope.RightPart.ConnectedComponent == component)
				{
					if (!ignoreList.Contains(rope.LeftPart.ConnectedComponent))
					{
						components.Enqueue(rope.LeftPart.ConnectedComponent);
					}
				}
				else if (rope.ConnectedComponent == component)
				{
					if (!ignoreList.Contains(rope.RightPart.ConnectedComponent))
					{
						components.Enqueue(rope.RightPart.ConnectedComponent);
					}
					if (!ignoreList.Contains(rope.LeftPart.ConnectedComponent))
					{
						components.Enqueue(rope.LeftPart.ConnectedComponent);
					}
				}
			}
			else if (((bool)rope.LeftPart || (bool)rope.RightPart) && rope.ConnectedComponent == component)
			{
				if ((bool)rope.RightPart && !ignoreList.Contains(rope.RightPart.ConnectedComponent))
				{
					components.Enqueue(rope.RightPart.ConnectedComponent);
				}
				if ((bool)rope.LeftPart && !ignoreList.Contains(rope.LeftPart.ConnectedComponent))
				{
					components.Enqueue(rope.LeftPart.ConnectedComponent);
				}
			}
		}
	}

	public void FindConnectedComponents()
	{
		StartConnectedComponentSearch();
		while (!m_componentSearchState.finished)
		{
			FindConnectedComponents(m_componentSearchState);
		}
		m_componentSearchState = null;
		FindComponentsConnectedByRope();
	}

	public void FinishConnectedComponentSearch()
	{
		if (m_componentSearchState == null)
		{
			return;
		}
		int num = 0;
		while (!m_componentSearchState.finished)
		{
			FindConnectedComponents(m_componentSearchState);
			num++;
			if (num > 100)
			{
				break;
			}
		}
		m_componentSearchState = null;
		InitializeEngines();
		CountActiveParts();
		FindComponentsConnectedByRope();
	}

	[ContextMenu("Start component search")]
	private void StartConnectedComponentSearch()
	{
		m_componentSearchState = new ComponentSearchState();
		foreach (BasePart part in m_parts)
		{
			part.SearchConnectedComponent = -1;
			m_componentSearchState.parts.Enqueue(part);
		}
	}

	private void FindConnectedComponents(ComponentSearchState state)
	{
		state.updatesUsed++;
		if (state.connectedParts.Count == 0)
		{
			while (state.parts.Count > 0)
			{
				BasePart basePart = state.parts.Dequeue();
				if ((bool)basePart && basePart.SearchConnectedComponent == -1)
				{
					state.component = default(ConnectedComponent);
					state.component.motorWheels = new List<MotorWheel>();
					state.component.poweredUmbrellas = new List<PoweredUmbrella>();
					state.connectedParts = new Queue<BasePart>();
					state.connectedParts.Enqueue(basePart);
					break;
				}
			}
		}
		if (state.connectedParts.Count > 0)
		{
			int num = 0;
			while (state.connectedParts.Count > 0)
			{
				BasePart basePart2 = state.connectedParts.Dequeue();
				if ((bool)basePart2 && basePart2.SearchConnectedComponent == -1)
				{
					basePart2.SearchConnectedComponent = state.componentIndex;
					state.component.partCount++;
					state.component.powerConsumption += basePart2.m_powerConsumption;
					state.component.enginePower += basePart2.m_enginePower * m_enginePowerFactor;
					if (basePart2.m_enginePower > 0f && basePart2.m_partType != BasePart.PartType.Pig)
					{
						state.component.hasEngine = true;
					}
					if (basePart2 is Gearbox)
					{
						state.component.hasGearbox = true;
						state.component.gearbox = basePart2 as Gearbox;
					}
					if (basePart2.m_partType == BasePart.PartType.MotorWheel)
					{
						state.component.motorWheels.Add(basePart2.GetComponent<MotorWheel>());
					}
					if (basePart2.m_partType == BasePart.PartType.PoweredUmbrella)
					{
						state.component.poweredUmbrellas.Add(basePart2.GetComponent<PoweredUmbrella>());
					}
					FindConnectedParts(basePart2, ref state.connectedParts);
					num++;
					if (num > 5 && state.connectedParts.Count > 0)
					{
						return;
					}
				}
			}
			state.connectedComponents.Add(state.component);
			state.componentIndex = state.connectedComponents.Count;
		}
		if (state.parts.Count != 0 || state.connectedParts.Count != 0)
		{
			return;
		}
		foreach (BasePart part in m_parts)
		{
			if ((bool)part)
			{
				part.ConnectedComponent = part.SearchConnectedComponent;
				m_connectedComponents = state.connectedComponents;
			}
		}
		state.finished = true;
	}

	public void FindConnectedParts(BasePart part, ref Queue<BasePart> parts)
	{
		foreach (JointConnectionStruct item in m_jointMap)
		{
			if (item.partA == part && item.partB.SearchConnectedComponent == -1)
			{
				parts.Enqueue(item.partB);
			}
			else if (item.partB == part && item.partA.SearchConnectedComponent == -1)
			{
				parts.Enqueue(item.partA);
			}
		}
		if (part.enclosedPart != null && part.enclosedPart.SearchConnectedComponent == -1)
		{
			parts.Enqueue(part.enclosedPart);
		}
		if (part.enclosedInto != null && part.enclosedInto.SearchConnectedComponent == -1)
		{
			parts.Enqueue(part.enclosedInto);
		}
	}

	public List<BasePart> FindConnectedParts(BasePart part)
	{
		List<BasePart> list = new List<BasePart>();
		foreach (JointConnectionStruct item in m_jointMap)
		{
			if (item.partA == part)
			{
				list.Add(item.partB);
			}
			else if (item.partB == part)
			{
				list.Add(item.partA);
			}
		}
		if (part.enclosedInto != null)
		{
			list.Add(part.enclosedInto);
		}
		if (part.enclosedPart != null)
		{
			list.Add(part.enclosedPart);
		}
		return list;
	}

	public bool PartIsConnected(BasePart part)
	{
		for (int i = 0; i < m_jointMap.Count; i++)
		{
			if (m_jointMap[i].partA == part)
			{
				return true;
			}
			if (m_jointMap[i].partB == part)
			{
				return true;
			}
		}
		return false;
	}

	private void InitializeEngines()
	{
		foreach (BasePart part in m_parts)
		{
			part.InitializeEngine();
		}
	}

	public void StopContraption()
	{
		for (int i = 0; i < m_parts.Count; i++)
		{
			BasePart basePart = m_parts[i];
			if ((bool)basePart && (bool)basePart.gameObject)
			{
				UnityEngine.Object.Destroy(m_parts[i].gameObject);
			}
		}
		m_running = false;
	}

	public float GetJointConnectionStrength(BasePart.JointConnectionStrength strength)
	{
		switch (strength)
		{
		case BasePart.JointConnectionStrength.Weak:
			return WPFMonoBehaviour.gameData.m_jointConnectionStrengthWeak;
		case BasePart.JointConnectionStrength.Normal:
			return WPFMonoBehaviour.gameData.m_jointConnectionStrengthNormal;
		case BasePart.JointConnectionStrength.High:
			return WPFMonoBehaviour.gameData.m_jointConnectionStrengthHigh;
		case BasePart.JointConnectionStrength.Extreme:
			return WPFMonoBehaviour.gameData.m_jointConnectionStrengthExtreme;
		case BasePart.JointConnectionStrength.HighlyExtreme:
			return WPFMonoBehaviour.gameData.m_jointConnectionStrengthHighlyExtreme;
		default:
			return 0f;
		}
	}

	private void AddFixedJoint(BasePart part, BasePart other)
	{
		other.EnsureRigidbody();
		Joint joint = null;
		if (part.m_jointType == BasePart.JointType.HingeJoint || other.m_jointType == BasePart.JointType.HingeJoint)
		{
			HingeJoint hingeJoint = part.gameObject.AddComponent<HingeJoint>();
			hingeJoint.autoConfigureConnectedAnchor = false;
			hingeJoint.anchor = part.transform.InverseTransformPoint(part.transform.position + other.transform.position - part.transform.position) * 0.5f;
			hingeJoint.connectedAnchor = other.transform.InverseTransformPoint(other.transform.position + part.transform.position - other.transform.position) * 0.5f;
			JointLimits limits = hingeJoint.limits;
			limits.min = -0.1f;
			limits.max = 0.1f;
			hingeJoint.limits = limits;
			hingeJoint.axis = Vector3.forward;
			hingeJoint.useLimits = true;
			joint = hingeJoint;
		}
		else
		{
			joint = part.gameObject.AddComponent<FixedJoint>();
		}
		joint.connectedBody = other.rigidbody;
		joint.enablePreprocessing = part.JointPreprocessing && other.JointPreprocessing;
		joint.enablePreprocessing = false;
		float jointConnectionStrength = GetJointConnectionStrength(part.GetJointConnectionStrength());
		float jointConnectionStrength2 = GetJointConnectionStrength(other.GetJointConnectionStrength());
		float breakForce = jointConnectionStrength + jointConnectionStrength2;
		joint.breakForce = breakForce;
		AddJointToMap(part, other, joint);
	}

	public void MoveOnGrid(int dx, int dy)
	{
		m_partMap.Clear();
		foreach (BasePart part in m_parts)
		{
			int num = part.m_coordX + dx;
			int num2 = part.m_coordY + dy;
			if (num >= WPFMonoBehaviour.levelManager.GridXMin && num <= WPFMonoBehaviour.levelManager.GridXMax && num2 >= 0 && num2 < WPFMonoBehaviour.levelManager.GridHeight)
			{
				SetPartPos(num, num2, part);
			}
		}
	}

	public bool CanMoveOnGrid(int dx, int dy)
	{
		if (m_parts.Count == 0)
		{
			return false;
		}
		foreach (BasePart part in m_parts)
		{
			int num = part.m_coordX + dx;
			int num2 = part.m_coordY + dy;
			if (num < WPFMonoBehaviour.levelManager.GridXMin || num > WPFMonoBehaviour.levelManager.GridXMax || num2 < 0 || num2 >= WPFMonoBehaviour.levelManager.GridHeight)
			{
				return false;
			}
		}
		return true;
	}

	private void SetPartPos(int x, int y, BasePart part)
	{
		if ((bool)part)
		{
			part.m_coordX = x;
			part.m_coordY = y;
			float num = (0f - (float)(x + 2 * y)) / 100000f;
			part.transform.localPosition = Vector3.right * x + Vector3.up * y + Vector3.forward * (-0.1f + part.m_ZOffset + num);
		}
		if (part == null || part.m_enclosedInto == null)
		{
			int key = x + y * 1000;
			m_partMap[key] = part;
		}
	}

	public BasePart FindPartAt(int x, int y)
	{
		int key = x + y * 1000;
		BasePart value = null;
		m_partMap.TryGetValue(key, out value);
		return value;
	}

	public bool IsPartTypeAt(int x, int y, BasePart.PartType type, BasePart.GridRotation rotation)
	{
		int key = x + y * 1000;
		BasePart value = null;
		m_partMap.TryGetValue(key, out value);
		if ((bool)value)
		{
			return value.m_partType == type && value.m_gridRotation == rotation;
		}
		return false;
	}

	public BasePart FindPartOfType(BasePart.PartType type)
	{
		foreach (BasePart part in m_parts)
		{
			if (part.m_partType == type)
			{
				return part;
			}
		}
		return null;
	}

	public List<BasePart> FindNeighbours(int x, int y)
	{
		List<BasePart> list = new List<BasePart>();
		BasePart basePart = FindPartAt(x - 1, y);
		if ((bool)basePart)
		{
			list.Add(basePart);
		}
		basePart = FindPartAt(x + 1, y);
		if ((bool)basePart)
		{
			list.Add(basePart);
		}
		basePart = FindPartAt(x, y - 1);
		if ((bool)basePart)
		{
			list.Add(basePart);
		}
		basePart = FindPartAt(x, y + 1);
		if ((bool)basePart)
		{
			list.Add(basePart);
		}
		return list;
	}

	public void RefreshNeighbours(int x, int y)
	{
		m_isValidationRequired = true;
		BasePart basePart = FindPartAt(x - 1, y);
		if (basePart != null)
		{
			basePart.OnChangeConnections();
		}
		BasePart basePart2 = FindPartAt(x + 1, y);
		if (basePart2 != null)
		{
			basePart2.OnChangeConnections();
		}
		BasePart basePart3 = FindPartAt(x, y + 1);
		if (basePart3 != null)
		{
			basePart3.OnChangeConnections();
		}
		BasePart basePart4 = FindPartAt(x, y - 1);
		if (basePart4 != null)
		{
			basePart4.OnChangeConnections();
		}
		if (HasSuperGlue && (bool)GlueVisualization)
		{
			GlueVisualization.ShowSuperGlue(this, GlueVisualization.CurrentGlue);
		}
	}

	public void RefreshNeighboursVisual(int x, int y)
	{
		BasePart basePart = FindPartAt(x - 1, y);
		if (basePart != null)
		{
			basePart.ChangeVisualConnections();
		}
		BasePart basePart2 = FindPartAt(x + 1, y);
		if (basePart2 != null)
		{
			basePart2.ChangeVisualConnections();
		}
		BasePart basePart3 = FindPartAt(x, y + 1);
		if (basePart3 != null)
		{
			basePart3.ChangeVisualConnections();
		}
		BasePart basePart4 = FindPartAt(x, y - 1);
		if (basePart4 != null)
		{
			basePart4.ChangeVisualConnections();
		}
		if (HasSuperGlue && (bool)GlueVisualization)
		{
			GlueVisualization.ShowSuperGlue(this, GlueVisualization.CurrentGlue);
		}
	}

	public BasePart SetPartAt(int x, int y, BasePart newPart)
	{
		return SetPartAt(x, y, newPart, true);
	}

	public BasePart SetPartAt(int x, int y, BasePart newPart, bool refreshNeighbours)
	{
		BasePart basePart = RemovePartsAt(x, y);
		newPart.transform.parent = base.transform;
		newPart.contraption = this;
		SetPartPos(x, y, newPart);
		m_parts.Add(newPart);
		if (newPart.m_partType == BasePart.PartType.Pig && m_hasSuperMagnet)
		{
			SuperMagnet component = newPart.GetComponent<SuperMagnet>();
			if (component == null)
			{
				newPart.gameObject.AddComponent<SuperMagnet>();
			}
		}
		if (newPart.IsEngine() && m_enginePowerFactor > 1f)
		{
			AddTurboChargeEffect(newPart.gameObject);
		}
		if (newPart.m_partType == BasePart.PartType.Pig && m_hasNightVision)
		{
			ApplyNightVisionGoggles();
		}
		if ((bool)basePart && basePart.CanBeEnclosed() && newPart.CanEncloseParts())
		{
			newPart.enclosedPart = basePart;
			m_parts.Add(basePart);
		}
		else
		{
			if (newPart.CanBeEnclosed() && (bool)basePart && basePart.CanEncloseParts())
			{
				BasePart enclosedPart = basePart.enclosedPart;
				basePart.enclosedPart = newPart;
				m_parts.Add(basePart);
				SetPartPos(x, y, basePart);
				if (refreshNeighbours)
				{
					basePart.OnChangeConnections();
					RefreshNeighbours(x, y);
				}
				return enclosedPart;
			}
			if ((bool)basePart && (bool)basePart.enclosedPart && newPart.CanEncloseParts())
			{
				newPart.enclosedPart = basePart.enclosedPart;
				basePart.enclosedPart = null;
				m_parts.Add(newPart.enclosedPart);
				if (refreshNeighbours)
				{
					newPart.OnChangeConnections();
					RefreshNeighbours(x, y);
				}
				return basePart;
			}
			if ((bool)basePart)
			{
				if (refreshNeighbours)
				{
					newPart.OnChangeConnections();
					RefreshNeighbours(x, y);
				}
				return basePart;
			}
		}
		if (refreshNeighbours)
		{
			newPart.OnChangeConnections();
			RefreshNeighbours(x, y);
		}
		m_isValidationRequired = true;
		return null;
	}

	public BasePart RemovePartsAt(int x, int y)
	{
		BasePart basePart = FindPartAt(x, y);
		SetPartPos(x, y, null);
		if ((bool)basePart)
		{
			m_parts.Remove(basePart);
			if ((bool)basePart.enclosedPart)
			{
				m_parts.Remove(basePart.enclosedPart);
			}
		}
		return basePart;
	}

	public BasePart RemovePartAt(int x, int y)
	{
		BasePart basePart = FindPartAt(x, y);
		if ((bool)basePart)
		{
			BasePart enclosedPart = basePart.enclosedPart;
			if ((bool)enclosedPart)
			{
				basePart.enclosedPart = null;
				enclosedPart.enclosedInto = null;
				SetPartPos(x, y, basePart);
				basePart = enclosedPart;
			}
			else
			{
				SetPartPos(x, y, null);
			}
		}
		if ((bool)basePart)
		{
			m_parts.Remove(basePart);
		}
		RefreshNeighbours(x, y);
		return basePart;
	}

	public void RemovePart(BasePart part)
	{
		if ((bool)part)
		{
			if ((bool)part.enclosedPart)
			{
				part.enclosedPart.enclosedInto = null;
				part.enclosedPart = null;
			}
			m_parts.Remove(part);
		}
	}

	public void RemoveAllDynamicParts()
	{
		List<BasePart> list = new List<BasePart>();
		foreach (BasePart part in m_parts)
		{
			if (!part.m_static)
			{
				UnityEngine.Object.Destroy(part.gameObject);
				list.Add(part);
			}
		}
		foreach (BasePart item in list)
		{
			RemovePartAt(item.m_coordX, item.m_coordY);
		}
	}

	public void AutoAlign(BasePart part)
	{
		if (part.enclosedInto != null || part.m_autoAlign == BasePart.AutoAlignType.None)
		{
			return;
		}
		if (part.m_autoAlign == BasePart.AutoAlignType.Rotate)
		{
			BasePart.JointConnectionDirection jointConnectionDirection = BasePart.JointConnectionDirection.Any;
			if (IsConnectionSourceTo(part.m_coordX - 1, part.m_coordY, BasePart.Direction.Right))
			{
				jointConnectionDirection = BasePart.JointConnectionDirection.Left;
			}
			else if (IsConnectionSourceTo(part.m_coordX + 1, part.m_coordY, BasePart.Direction.Left))
			{
				jointConnectionDirection = BasePart.JointConnectionDirection.Right;
			}
			else if (IsConnectionSourceTo(part.m_coordX, part.m_coordY + 1, BasePart.Direction.Down))
			{
				jointConnectionDirection = BasePart.JointConnectionDirection.Up;
			}
			else if (IsConnectionSourceTo(part.m_coordX, part.m_coordY - 1, BasePart.Direction.Up))
			{
				jointConnectionDirection = BasePart.JointConnectionDirection.Down;
			}
			if ((bool)part.GetComponent<Rope>())
			{
				if (IsPartTypeAt(part.m_coordX - 1, part.m_coordY, BasePart.PartType.Rope, BasePart.GridRotation.Deg_0))
				{
					jointConnectionDirection = BasePart.JointConnectionDirection.Left;
				}
				else if (IsPartTypeAt(part.m_coordX + 1, part.m_coordY, BasePart.PartType.Rope, BasePart.GridRotation.Deg_0))
				{
					jointConnectionDirection = BasePart.JointConnectionDirection.Right;
				}
				else if (IsPartTypeAt(part.m_coordX, part.m_coordY + 1, BasePart.PartType.Rope, BasePart.GridRotation.Deg_270))
				{
					jointConnectionDirection = BasePart.JointConnectionDirection.Up;
				}
				else if (IsPartTypeAt(part.m_coordX, part.m_coordY - 1, BasePart.PartType.Rope, BasePart.GridRotation.Deg_270))
				{
					jointConnectionDirection = BasePart.JointConnectionDirection.Down;
				}
			}
			if (jointConnectionDirection == BasePart.JointConnectionDirection.Any)
			{
				return;
			}
			BasePart.GridRotation gridRotation = part.AutoAlignRotation(jointConnectionDirection);
			if ((bool)part.GetComponent<Rope>())
			{
				if (gridRotation == BasePart.GridRotation.Deg_180)
				{
					gridRotation = BasePart.GridRotation.Deg_0;
				}
				if (gridRotation == BasePart.GridRotation.Deg_90)
				{
					gridRotation = BasePart.GridRotation.Deg_270;
				}
			}
			part.SetRotation(gridRotation);
			part.OnChangeConnections();
			RefreshNeighboursVisual(part.m_coordX, part.m_coordY);
		}
		else if (part.m_autoAlign == BasePart.AutoAlignType.FlipVertically)
		{
			if (IsChassisPart(part.m_coordX + 1, part.m_coordY))
			{
				part.SetFlipped(false);
			}
			else if (IsChassisPart(part.m_coordX - 1, part.m_coordY))
			{
				part.SetFlipped(true);
			}
		}
	}

	public bool Flip(BasePart part)
	{
		bool result = false;
		if (part.m_autoAlign == BasePart.AutoAlignType.FlipVertically)
		{
			for (int i = 0; i < 3; i++)
			{
				part.SetFlipped(!part.IsFlipped());
				result = i != 1;
				if (part.m_jointConnectionDirection == BasePart.JointConnectionDirection.Any || CanConnectTo(part, BasePart.ConvertDirection(part.GetJointConnectionDirection())))
				{
					break;
				}
			}
		}
		else if (part.m_autoAlign == BasePart.AutoAlignType.Rotate)
		{
			if (part.m_jointConnectionDirection == BasePart.JointConnectionDirection.Any)
			{
				part.RotateClockwise();
				part.OnChangeConnections();
				RefreshNeighboursVisual(part.m_coordX, part.m_coordY);
				result = true;
			}
			else
			{
				for (int j = 0; j < 5; j++)
				{
					part.RotateClockwise();
					result = j != 3;
					if ((bool)part.GetComponent<Rope>())
					{
						if (part.m_gridRotation == BasePart.GridRotation.Deg_0 || part.m_gridRotation == BasePart.GridRotation.Deg_270)
						{
							break;
						}
					}
					else if (CanConnectTo(part, part.GetJointConnectionDirection()))
					{
						break;
					}
				}
				RefreshNeighboursVisual(part.m_coordX, part.m_coordY);
			}
		}
		return result;
	}

	private bool IsChassisPart(int coordX, int coordY)
	{
		BasePart basePart = FindPartAt(coordX, coordY);
		if (!basePart)
		{
			return false;
		}
		return basePart.IsPartOfChassis();
	}

	private bool IsConnectionSourceTo(int coordX, int coordY, BasePart.Direction direction)
	{
		BasePart basePart = FindPartAt(coordX, coordY);
		if (!basePart)
		{
			return false;
		}
		return basePart.m_jointConnectionType == BasePart.JointConnectionType.Source && (basePart.CanConnectTo(direction) || basePart.CanCustomConnectTo(direction));
	}

	public bool CanPlaceSpecificPartAt(int coordX, int coordY, BasePart newPart)
	{
		BasePart basePart = FindPartAt(coordX, coordY);
		if ((bool)basePart && (bool)basePart.enclosedPart)
		{
			basePart = basePart.enclosedPart;
		}
		if (!basePart)
		{
			return true;
		}
		if (basePart.m_static && (!basePart.CanEncloseParts() || !newPart.CanBeEnclosed()))
		{
			return false;
		}
		if (basePart.CanBeEnclosed() && newPart.CanEncloseParts())
		{
			return true;
		}
		return true;
	}

	public void Update()
	{
		if (!m_running)
		{
			return;
		}
		if (m_componentSearchState != null)
		{
			FindConnectedComponents(m_componentSearchState);
			if (m_componentSearchState.finished)
			{
				m_componentSearchState = null;
				InitializeEngines();
				CountActiveParts();
				FindComponentsConnectedByRope();
			}
		}
		if ((bool)m_pig)
		{
			if (m_pig.rigidbody.linearVelocity.magnitude < 0.2f)
			{
				m_stopTimer += Time.deltaTime;
			}
			else
			{
				m_stopTimer = 0f;
			}
		}
		for (int i = 0; i < GuiManager.PointerCount; i++)
		{
			GuiManager.Pointer pointer = GuiManager.GetPointer(i);
			if (!pointer.down || pointer.onWidget)
			{
				continue;
			}
			Vector3 position = pointer.position;
			position.z = m_gameCamera.farClipPlane;
			Vector3 vector = WPFMonoBehaviour.ScreenToZ0(position);
			foreach (BasePart part in m_parts)
			{
				if ((bool)part)
				{
					Vector3 position2 = part.transform.position;
					position2.z = 0f;
					if (part.IsInInteractiveRadius(vector) && !part.enclosedPart && part.gameObject.layer != m_droppedSandbagLayer)
					{
						part.ProcessTouch(vector);
						EventManager.Send(default(UserInputEvent));
						break;
					}
				}
			}
		}
	}

	public void SetVisible(bool visible)
	{
		InternalSetVisible(base.transform, visible);
	}

	private void InternalSetVisible(Transform t, bool enable)
	{
		if (enable)
		{
			t.gameObject.SetActive(enable);
		}
		foreach (Transform item in t)
		{
			InternalSetVisible(item, enable);
		}
		if (!enable)
		{
			t.gameObject.SetActive(enable);
		}
	}

	public void RefreshConnections()
	{
		foreach (BasePart part in m_parts)
		{
			part.OnChangeConnections();
		}
	}

	private void CopyActiveStates(GameObject original, GameObject clone)
	{
		clone.SetActive(original.activeSelf);
		for (int i = 0; i < original.transform.childCount; i++)
		{
			CopyActiveStates(original.transform.GetChild(i).gameObject, clone.transform.GetChild(i).gameObject);
		}
	}

	public void SetTouchingGround(bool touching)
	{
		m_contraptionTouchingGround = touching;
	}

	public bool GetTouchingGround()
	{
		return m_contraptionTouchingGround;
	}

	public void SetHangingFromHook(bool hanging, EntityId id)
	{
		if (m_contraptionHangingFromHook.ContainsKey(id))
		{
			m_contraptionHangingFromHook[id] = hanging;
		}
		else
		{
			m_contraptionHangingFromHook.Add(id, hanging);
		}
	}

	public bool GetHangingFromHook()
	{
		return m_contraptionHangingFromHook.ContainsValue(true);
	}

	public void SetSwings(int swing)
	{
		m_numberOfSwings = swing;
	}

	public int GetSwings()
	{
		return m_numberOfSwings;
	}

	public Contraption Clone()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(base.gameObject);
		CopyActiveStates(base.gameObject, gameObject);
		return gameObject.GetComponent<Contraption>();
	}

	public bool ConsiderCollided()
	{
		return Time.time - m_timeLastCollided < 0.3f;
	}

	public void Freeze()
	{
		m_running = false;
		Rigidbody[] componentsInChildren = base.transform.GetComponentsInChildren<Rigidbody>();
		m_rigidbodyVelocityMap.Clear();
		Rigidbody[] array = componentsInChildren;
		foreach (Rigidbody rigidbody in array)
		{
			m_rigidbodyVelocityMap[rigidbody] = rigidbody.linearVelocity;
			rigidbody.isKinematic = true;
		}
	}

	public void Unfreeze()
	{
		Rigidbody[] componentsInChildren = base.transform.GetComponentsInChildren<Rigidbody>();
		Rigidbody[] array = componentsInChildren;
		foreach (Rigidbody rigidbody in array)
		{
			rigidbody.isKinematic = false;
			rigidbody.linearVelocity = m_rigidbodyVelocityMap[rigidbody];
		}
		m_running = true;
	}

	public bool ValidateContraption()
	{
		if (!m_isValidationRequired)
		{
			return m_lastValidation;
		}
		m_isValidationRequired = false;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		List<BasePart> list = new List<BasePart>();
		List<BasePart> list2 = new List<BasePart>();
		bool flag5 = true;
		foreach (BasePart part in m_parts)
		{
			if (part.m_partType == BasePart.PartType.Pig)
			{
				flag = true;
			}
			if (part.m_partType == BasePart.PartType.Egg)
			{
				flag2 = true;
			}
			if (part.m_partType == BasePart.PartType.Pumpkin)
			{
				flag3 = true;
			}
			if (part.m_partType == BasePart.PartType.TimeBomb)
			{
				flag4 = true;
			}
			if (part.IsPartOfChassis())
			{
				if (list.Count == 0)
				{
					list.Add(part);
				}
				list2.Add(part);
			}
			part.valid = true;
			if (!part.ValidatePart())
			{
				part.valid = false;
				flag5 = false;
			}
		}
		bool flag6 = false;
		bool flag7 = true;
		do
		{
			flag6 = false;
			flag7 = true;
			foreach (BasePart item in list2)
			{
				if (list.Contains(item))
				{
					continue;
				}
				List<BasePart> list3 = FindNeighbours(item.m_coordX, item.m_coordY);
				foreach (BasePart item2 in list3)
				{
					if ((bool)item2 && list.Contains(item2))
					{
						flag6 = true;
						list.Add(item);
						break;
					}
				}
				flag7 = false;
			}
		}
		while (flag6);
		if (WPFMonoBehaviour.levelManager.RequireConnectedContraption && !flag7)
		{
			foreach (BasePart item3 in list2)
			{
				if (item3.valid)
				{
					item3.valid = false;
				}
			}
			m_lastValidation = false;
			return m_lastValidation;
		}
		if (!flag5 || !flag || (WPFMonoBehaviour.levelManager.EggRequired && !flag2) || (WPFMonoBehaviour.levelManager.PumpkinRequired && !flag3))
		{
			m_lastValidation = false;
			return m_lastValidation;
		}
		m_lastValidation = true;
		return m_lastValidation;
	}

	public void MakeUnbreakable()
	{
		foreach (JointConnectionStruct item in m_jointMap)
		{
			if ((bool)item.joint)
			{
				item.joint.breakForce = float.PositiveInfinity;
			}
		}
	}

	public List<Joint> FindPartFixedJoints(BasePart part)
	{
		List<Joint> list = new List<Joint>();
		BasePart basePart = (part.enclosedInto ? part.enclosedInto : ((!part.enclosedPart) ? null : part.enclosedPart));
		for (int i = 0; i < m_jointMap.Count; i++)
		{
			JointConnectionStruct jointConnectionStruct = m_jointMap[i];
			if (!(jointConnectionStruct.joint == null) && (jointConnectionStruct.joint is FixedJoint || jointConnectionStruct.joint is HingeJoint) && (jointConnectionStruct.partA == part || jointConnectionStruct.partB == part || ((bool)basePart && (jointConnectionStruct.partA == basePart || jointConnectionStruct.partB == basePart))))
			{
				list.Add(jointConnectionStruct.joint);
			}
		}
		return list;
	}

	public void DestroyAllJoints()
	{
		foreach (JointConnectionStruct item in m_jointMap)
		{
			if ((bool)item.joint)
			{
				UnityEngine.Object.Destroy(item.joint);
			}
		}
		m_jointMap.Clear();
	}

	public IEnumerator OnJointDetached(bool waitOneFrame = true)
	{
		m_broken = true;
		if (waitOneFrame)
		{
			yield return 0;
		}
		List<JointConnectionStruct> j2r = new List<JointConnectionStruct>();
		foreach (JointConnectionStruct item in m_jointMap)
		{
			if (item.joint == null || item.partA == null || item.partB == null)
			{
				if ((bool)item.partA && (bool)item.partA.enclosedInto && item.partA.enclosedInto == item.partB)
				{
					item.partA.enclosedInto.enclosedPart = null;
					item.partA.enclosedInto.OnEnclosedPartDetached();
					item.partA.m_enclosedInto = null;
					item.partA.OnDetach();
				}
				if ((bool)item.partB && (bool)item.partB.enclosedInto && item.partB.enclosedInto == item.partA)
				{
					item.partB.enclosedInto.enclosedPart = null;
					item.partB.enclosedInto.OnEnclosedPartDetached();
					item.partB.m_enclosedInto = null;
					item.partB.OnDetach();
				}
				j2r.Add(item);
			}
		}
		foreach (JointConnectionStruct item2 in j2r)
		{
			m_jointMap.Remove(item2);
		}
		StartConnectedComponentSearch();
	}

	public void AddJointToMap(BasePart endJointA, BasePart endJointB, Joint joint)
	{
		JointConnectionStruct item = new JointConnectionStruct
		{
			partA = endJointA,
			partB = endJointB,
			joint = joint
		};
		m_jointMap.Add(item);
	}

	public bool HasComponentEngine(int componentIndex)
	{
		if (componentIndex >= 0 && componentIndex < m_connectedComponents.Count)
		{
			return m_connectedComponents[componentIndex].hasEngine;
		}
		return false;
	}

	public int ComponentPartCount(int componentIndex)
	{
		if (componentIndex >= 0 && componentIndex < m_connectedComponents.Count)
		{
			return m_connectedComponents[componentIndex].partCount;
		}
		return 0;
	}

	public bool HasPoweredPartsRunning(int componentIndex)
	{
		for (int i = 0; i < m_parts.Count; i++)
		{
			BasePart basePart = m_parts[i];
			if (basePart.ConnectedComponent == componentIndex && basePart.IsEnabled() && basePart.IsPowered())
			{
				return true;
			}
		}
		return false;
	}

	public void ApplySuperGlue(Glue.Type type)
	{
		if (!GlueVisualization)
		{
			GlueVisualization = base.gameObject.AddComponent<SuperGlueVisualization>();
			Singleton<AudioManager>.Instance.Play2dEffect(WPFMonoBehaviour.gameData.commonAudioCollection.SuperGlueApplied);
		}
		m_hasSuperGlue = true;
		GlueVisualization.ShowSuperGlue(this, type);
	}

	public void RemoveSuperGlue()
	{
		if ((bool)GlueVisualization)
		{
			GlueVisualization.RemoveSuperGlue(this);
		}
		m_hasSuperGlue = false;
	}

	private void AddTurboChargeEffect(GameObject part)
	{
		Transform transform = part.transform.Find(WPFMonoBehaviour.gameData.m_turboChargeEffect.name);
		if (transform == null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(WPFMonoBehaviour.gameData.m_turboChargeEffect, part.transform.position, Quaternion.identity);
			gameObject.name = WPFMonoBehaviour.gameData.m_turboChargeEffect.name;
			gameObject.transform.parent = part.transform;
		}
	}

	private void ResetTurboCharge()
	{
		m_enginePowerFactor = 1f;
		foreach (BasePart part in m_parts)
		{
			if (part.IsEngine())
			{
				Transform transform = part.transform.Find(WPFMonoBehaviour.gameData.m_turboChargeEffect.name);
				if ((bool)transform)
				{
					UnityEngine.Object.Destroy(transform.gameObject);
				}
			}
		}
	}

	private void ApplyTurboCharge()
	{
		if (m_enginePowerFactor != WPFMonoBehaviour.gameData.m_turboChargePowerFactor)
		{
			Singleton<AudioManager>.Instance.Play2dEffect(WPFMonoBehaviour.gameData.commonAudioCollection.TurboChargeApplied);
		}
		m_enginePowerFactor = WPFMonoBehaviour.gameData.m_turboChargePowerFactor;
		foreach (BasePart part in m_parts)
		{
			if (part.IsEngine())
			{
				AddTurboChargeEffect(part.gameObject);
			}
		}
	}

	private void ApplyNightVisionGoggles()
	{
		foreach (BasePart part in m_parts)
		{
			if (part.m_partType != BasePart.PartType.Pig)
			{
				continue;
			}
			if (nightVisionGogglesPrefab == null)
			{
				nightVisionGogglesPrefab = Resources.Load<GameObject>("Prefabs/NightVisionGoggles");
			}
			if (m_hasNightVision && nightVisionGoggles == null)
			{
				nightVisionGoggles = UnityEngine.Object.Instantiate(nightVisionGogglesPrefab);
				nightVisionGoggles.transform.parent = part.transform.Find("PigVisualization/Face/MaskHolder");
				nightVisionGoggles.transform.localPosition = Vector3.up * 0.02f;
				nightVisionGoggles.transform.localScale = Vector3.one;
				PigHat componentInChildren = part.transform.GetComponentInChildren<PigHat>(true);
				if ((bool)componentInChildren)
				{
					componentInChildren.Show(false);
				}
			}
			else if (!m_hasNightVision && nightVisionGoggles != null)
			{
				UnityEngine.Object.Destroy(nightVisionGoggles);
				PigHat componentInChildren2 = part.transform.GetComponentInChildren<PigHat>(true);
				if ((bool)componentInChildren2)
				{
					componentInChildren2.Show(true);
				}
			}
		}
	}
}
