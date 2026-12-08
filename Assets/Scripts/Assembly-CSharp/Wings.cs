using System.Collections.Generic;
using UnityEngine;

public class Wings : BasePart
{
	public float liftConstant = 0.8f;

	public float dragConstant = 0.8f;

	private ResponseCurve liftCoefficients = new ResponseCurve();

	public override bool ValidatePart()
	{
		if (!WPFMonoBehaviour.levelManager.RequireConnectedContraption)
		{
			return true;
		}
		List<BasePart> list = base.contraption.FindNeighbours(m_coordX, m_coordY);
		int num = 0;
		foreach (BasePart item in list)
		{
			if (item.IsPartOfChassis())
			{
				num++;
			}
		}
		if (num < 1)
		{
			return false;
		}
		return true;
	}

	protected override void OnFlipped()
	{
		Transform transform = base.transform.Find("WingSprite");
		if ((bool)transform)
		{
			transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, 0f - transform.localPosition.z);
		}
	}

	public override void ChangeVisualConnections()
	{
		bool flag = base.contraption.CanConnectTo(this, Direction.Up) || base.contraption.CanConnectTo(this, Direction.Left) || base.contraption.CanConnectTo(this, Direction.Right);
		bool flag2 = base.contraption.CanConnectTo(this, Direction.Down) || base.contraption.CanConnectTo(this, Direction.Left) || base.contraption.CanConnectTo(this, Direction.Right);
		bool active = flag;
		bool flag3 = flag2 || !flag;
		base.transform.Find("TopFrameSprite").gameObject.SetActive(active);
		base.transform.Find("BottomFrameSprite").gameObject.SetActive(flag3);
		Vector3 center = GetComponent<BoxCollider>().center;
		Vector3 size = GetComponent<BoxCollider>().size;
		if (!flag3)
		{
			GetComponent<BoxCollider>().center = new Vector3(center.x, 0.05f, center.z);
			GetComponent<BoxCollider>().size = new Vector3(size.x, 0.3f, size.z);
		}
		else
		{
			GetComponent<BoxCollider>().center = new Vector3(center.x, -0.15f, center.z);
			GetComponent<BoxCollider>().size = new Vector3(size.x, 0.6f, size.z);
		}
	}

	private void Start()
	{
		liftCoefficients.AddPoint(-180f, 0f);
		liftCoefficients.AddPoint(-135f, -0.2f);
		liftCoefficients.AddPoint(-90f, 0f);
		liftCoefficients.AddPoint(-45f, -0.2f);
		liftCoefficients.AddPoint(-10f, 0f);
		liftCoefficients.AddPoint(10f, 1.5f);
		liftCoefficients.AddPoint(15f, 1.75f);
		liftCoefficients.AddPoint(19f, 0.8f);
		liftCoefficients.AddPoint(22f, 0.1f);
		liftCoefficients.AddPoint(45f, 0.2f);
		liftCoefficients.AddPoint(90f, 0f);
		liftCoefficients.AddPoint(135f, -0.2f);
		liftCoefficients.AddPoint(180f, 0f);
	}

	public override void EnsureRigidbody()
	{
		if (base.rigidbody == null)
		{
			base.rigidbody = base.gameObject.AddComponent<Rigidbody>();
		}
		base.rigidbody.constraints = (RigidbodyConstraints)56;
		base.rigidbody.mass = m_mass;
		base.rigidbody.linearDamping = 1f;
		base.rigidbody.angularDamping = 0.2f;
		base.rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
	}

	public void FixedUpdate()
	{
		if ((bool)base.contraption && base.contraption.IsRunning)
		{
			Vector3 vector = base.rigidbody.linearVelocity - base.WindVelocity;
			base.WindVelocity = Vector3.zero;
			Vector3 right = base.transform.right;
			float num = ((!IsFlipped()) ? 1f : (-1f));
			float num2 = num * Mathf.Sign(Vector3.Cross(vector, right).z);
			float x = num2 * Vector3.Angle(vector, right);
			float num3 = liftCoefficients.Get(x);
			Vector3 vector2 = Vector3.Cross(base.transform.forward, vector.normalized);
			Vector3 vector3 = liftConstant * vector.sqrMagnitude * num3 * vector2;
			vector3 = Vector3.ClampMagnitude(vector3, 100f);
			base.rigidbody.AddForce(vector3, ForceMode.Force);
		}
	}
}
