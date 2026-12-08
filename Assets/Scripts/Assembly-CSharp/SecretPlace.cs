using System.Collections;
using UnityEngine;

public class SecretPlace : OneTimeCollectable
{
	private bool m_disablingGoal;

	private float m_animationTimer;

	[SerializeField]
	private SkullPopup m_skullPopup;

	protected override void Start()
	{
		base.Start();
		m_disablingGoal = false;
		if (GameProgress.GetBool("SECRET_DISCOVERED_" + Singleton<GameManager>.Instance.CurrentSceneName))
		{
			DisableGoal();
		}
	}

	public override void Collect()
	{
		if (!collected)
		{
			if ((bool)collectedEffect)
			{
				Object.Instantiate(collectedEffect, transform.position, transform.rotation);
			}
			AudioManager instance = Singleton<AudioManager>.Instance;
			instance.Play2dEffect(WPFMonoBehaviour.gameData.commonAudioCollection.bonusBoxCollected);
			collected = true;
			m_disablingGoal = true;
			m_animationTimer = 0f;
			OnCollected();
		}
	}

	private void Update()
	{
		if (m_disablingGoal)
		{
			m_animationTimer += Time.deltaTime;
			if (m_animationTimer < 0.2f)
			{
				transform.localScale += Vector3.one * Time.deltaTime;
				return;
			}
			if (m_animationTimer < 1f)
			{
				transform.localScale -= Vector3.one * Time.deltaTime;
				return;
			}
			DisableGoal();
			m_disablingGoal = false;
		}
	}

	public override void OnCollected()
	{
		StartCoroutine(ShowPopup());
		GameProgress.SetBool("SECRET_DISCOVERED_" + Singleton<GameManager>.Instance.CurrentSceneName, true);
		GameProgress.AddSecretSkull();
	}

	private IEnumerator ShowPopup()
	{
		yield return new WaitForSeconds(0.5f);
		Object.Instantiate(m_skullPopup.gameObject, WPFMonoBehaviour.hudCamera.transform.position + Vector3.forward * 50f, Quaternion.identity);
	}

	protected override string GetNameKey()
	{
		return string.Empty;
	}
}
