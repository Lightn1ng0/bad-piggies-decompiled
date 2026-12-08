using System.Collections;
using UnityEngine;

public class SecretStatue : OneTimeCollectable
{
	[SerializeField]
	private GameObject statuePopup;

	private PointLightSource pls;

	protected override void Start()
	{
		base.Start();
		pls = GetComponent<PointLightSource>();
		if (GameProgress.GetBool("SECRET_DISCOVERED_" + Singleton<GameManager>.Instance.CurrentSceneName + "_statue"))
		{
			DisableGoal();
		}
	}

	private void OnTriggerEnter(Collider c)
	{
		CheckIfSeen(c);
	}

	private void OnTriggerStay(Collider c)
	{
		CheckIfSeen(c);
	}

	private void CheckIfSeen(Collider c)
	{
		if (disabled || WPFMonoBehaviour.levelManager.gameState == LevelManager.GameState.Completed)
		{
			return;
		}
		LightTrigger component = c.GetComponent<LightTrigger>();
		if (!component)
		{
			return;
		}
		PointLightSource lightSource = component.LightSource;
		if ((bool)lightSource && lightSource.lightType == PointLightMask.LightType.PointLight)
		{
			Collect();
		}
		else
		{
			if (lightSource.lightType != PointLightMask.LightType.BeamLight)
			{
				return;
			}
			if (Vector3.Distance(base.transform.position, lightSource.beamArcCenter) < lightSource.colliderSize)
			{
				Collect();
				return;
			}
			float beamAngle = lightSource.beamAngle;
			float num = 0f;
			Vector3 vector = Vector3.up * base.transform.position.y + Vector3.right * base.transform.position.x;
			Vector3 vector2 = Vector3.up * c.transform.position.y + Vector3.right * c.transform.position.x;
			Vector3 vector3 = vector - vector2;
			num = Vector3.Angle(vector3, lightSource.transform.up);
			if (num < beamAngle * 0.5f)
			{
				Collect();
			}
		}
	}

	protected override void DisableGoal(bool disable = true)
	{
		disabled = disable;
		for (int i = 0; i < components.Length; i++)
		{
			if (components[i] is Collider)
			{
				(components[i] as Collider).enabled = !disable;
			}
		}
		pls.usesCurves = !disable;
		pls.isEnabled = disable;
	}

	public override void Collect()
	{
		if (!collected)
		{
			if ((bool)collectedEffect)
			{
				Object.Instantiate(collectedEffect, base.transform.position, base.transform.rotation);
			}
			AudioManager instance = Singleton<AudioManager>.Instance;
			instance.Play2dEffect(WPFMonoBehaviour.gameData.commonAudioCollection.secretStatueFound);
			collected = true;
			pls.isEnabled = collected;
			OnCollected();
		}
	}

	public override void OnCollected()
	{
		StartCoroutine(ShowPopup());
		GameProgress.SetBool("SECRET_DISCOVERED_" + Singleton<GameManager>.Instance.CurrentSceneName + "_statue", true);
		GameProgress.AddSecretStatue();
	}

	private IEnumerator ShowPopup()
	{
		yield return new WaitForSeconds(0.5f);
		Object.Instantiate(statuePopup.gameObject, WPFMonoBehaviour.hudCamera.transform.position + Vector3.forward * 50f, Quaternion.identity);
	}

	protected override string GetNameKey()
	{
		return string.Empty;
	}
}
