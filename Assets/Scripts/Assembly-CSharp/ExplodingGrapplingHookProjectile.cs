using System;
using System.Collections;
using UnityEngine;

public class ExplodingGrapplingHookProjectile : WPFMonoBehaviour
{
	public Action OnExplosion;

	[SerializeField]
	private float m_explosionImpulse;

	[SerializeField]
	private float m_explosionRadius;

	[SerializeField]
	private float m_force;

	[SerializeField]
	private float m_ttl;

	[SerializeField]
	private GameObject m_smokeCloud;

	private bool m_triggered;

	private Renderer m_renderer;

	private Vector3 m_forceDirection;

	private void Start()
	{
		m_triggered = false;
		m_renderer = GetComponentInChildren<Renderer>();
		EventManager.Connect<UIEvent>(OnUIEvent);
		m_forceDirection = base.transform.parent.TransformDirection(Vector3.right).normalized;
		base.rigidbody.AddForceAtPosition(m_forceDirection * m_force, Vector3.zero, ForceMode.Impulse);
		if (base.rigidbody == null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else
		{
			StartCoroutine(TTL(m_ttl));
		}
	}

	private void OnDestroy()
	{
		EventManager.Disconnect<UIEvent>(OnUIEvent);
	}

	private void OnCollisionEnter(Collision collision)
	{
		Explode();
	}

	private void FixedUpdate()
	{
	}

	public void Explode()
	{
		if (m_triggered)
		{
			return;
		}
		m_triggered = true;
		Collider[] array = Physics.OverlapSphere(base.transform.position, m_explosionRadius);
		Collider[] array2 = array;
		foreach (Collider collider in array2)
		{
			GameObject gameObject = FindParentWithRigidBody(collider.gameObject);
			if (gameObject != null)
			{
				int num = CountChildColliders(gameObject, 0);
				AddExplosionForce(gameObject, 1f / (float)num);
			}
			TNT component = collider.GetComponent<TNT>();
			if ((bool)component)
			{
				component.Explode();
			}
		}
		WPFMonoBehaviour.effectManager.CreateParticles(m_smokeCloud, base.transform.position - Vector3.forward * 12f, true);
		Singleton<AudioManager>.Instance.SpawnOneShotEffect(WPFMonoBehaviour.gameData.commonAudioCollection.tntExplosion, base.transform.position);
		StartCoroutine(ShineLight());
		if (OnExplosion != null)
		{
			OnExplosion();
		}
	}

	private int CountChildColliders(GameObject obj, int count)
	{
		if ((bool)obj.GetComponent<Collider>())
		{
			count++;
		}
		for (int i = 0; i < obj.transform.childCount; i++)
		{
			count = CountChildColliders(obj.transform.GetChild(i).gameObject, count);
		}
		return count;
	}

	private GameObject FindParentWithRigidBody(GameObject obj)
	{
		if ((bool)obj.GetComponent<Rigidbody>())
		{
			return obj;
		}
		if ((bool)obj.transform.parent)
		{
			return FindParentWithRigidBody(obj.transform.parent.gameObject);
		}
		return null;
	}

	private void AddExplosionForce(GameObject target, float forceFactor)
	{
		Vector3 vector = target.transform.position - base.transform.position;
		float f = Mathf.Max(vector.magnitude, 1f);
		float num = forceFactor * m_explosionImpulse / Mathf.Pow(f, 1.5f);
		Rigidbody component = target.GetComponent<Rigidbody>();
		if (component.mass < 0.1f)
		{
			num *= component.mass;
		}
		else if (component.mass < 0.4f)
		{
			num *= component.mass / 0.4f;
		}
		component.AddForce(num * vector.normalized, ForceMode.Impulse);
	}

	private IEnumerator ShineLight()
	{
		PointLightSource pls = GetComponentInChildren<PointLightSource>();
		if ((bool)pls)
		{
			if (m_renderer != null)
			{
				m_renderer.enabled = false;
			}
			pls.onLightTurnOff = (Action)Delegate.Combine(pls.onLightTurnOff, (Action)delegate
			{
				base.gameObject.SetActive(false);
			});
			pls.isEnabled = true;
			yield return new WaitForSeconds(pls.turnOnCurve[pls.turnOnCurve.length - 1].time);
			pls.isEnabled = false;
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	private IEnumerator TTL(float ttl)
	{
		float current = 0f;
		while (current < ttl)
		{
			current += Time.deltaTime;
			yield return null;
		}
		Explode();
	}

	private void OnUIEvent(UIEvent data)
	{
		if (data.type == UIEvent.Type.Building)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}
}
