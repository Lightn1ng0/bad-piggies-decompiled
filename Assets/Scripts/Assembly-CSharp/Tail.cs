using System.Collections.Generic;
using UnityEngine;

public class Tail : BasePart
{
	public float liftConstant;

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

	private void Start()
	{
		liftCoefficients.AddPoint(-180f, 0f);
		liftCoefficients.AddPoint(-135f, -1.5f);
		liftCoefficients.AddPoint(-90f, 0f);
		liftCoefficients.AddPoint(-45f, -1.5f);
		liftCoefficients.AddPoint(-10f, 0f);
		liftCoefficients.AddPoint(10f, 1f);
		liftCoefficients.AddPoint(45f, 1.5f);
		liftCoefficients.AddPoint(90f, 0f);
		liftCoefficients.AddPoint(135f, -1.5f);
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
			float num2 = Vector3.Angle(new Vector3(num, 0f, 0f), right);
			float num3 = Mathf.Sign(Vector3.Cross(new Vector3(1f, 0f, 0f), right).z);
			num2 = num3 * num2;
			float angle = 0.4f * (num2 - 30f);
			right = Quaternion.AngleAxis(angle, base.transform.forward) * right;
			float num4 = num * Mathf.Sign(Vector3.Cross(vector, right).z);
			float x = num4 * Vector3.Angle(vector, right);
			float num5 = liftCoefficients.Get(x);
			Vector3 vector2 = Vector3.Cross(base.transform.forward, vector.normalized);
			Vector3 vector3 = liftConstant * vector.sqrMagnitude * num5 * vector2;
			vector3 = Vector3.ClampMagnitude(vector3, 100f);
			base.rigidbody.AddForce(vector3, ForceMode.Force);
		}
	}
}
