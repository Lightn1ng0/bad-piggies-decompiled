using System;
using UnityEngine;

public class ObjectiveSlot : MonoBehaviour
{
	private GameObject m_succeededImage;

	private bool bShrinking;

	private bool bGrowing;

	private float animTimer;

	private void Awake()
	{
		m_succeededImage = base.transform.Find("Succeeded").gameObject;
		m_succeededImage.GetComponent<Renderer>().enabled = false;
		bShrinking = false;
		bGrowing = false;
	}

	public void SetSucceeded()
	{
		bGrowing = true;
		animTimer = 0.2f;
	}

	public void SetSucceededImmediate()
	{
		GetComponent<Renderer>().enabled = false;
		m_succeededImage.GetComponent<Renderer>().enabled = true;
	}

	public void SetChallenge(Challenge challenge)
	{
		foreach (Challenge.IconPlacement icon in challenge.Icons)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(icon.icon);
			gameObject.transform.parent = base.transform;
			gameObject.transform.localPosition = icon.position;
			Material sharedMaterial = gameObject.GetComponent<Renderer>().sharedMaterial;
			gameObject.GetComponent<Renderer>().sharedMaterial = AtlasMaterials.Instance.GetCachedMaterialInstance(sharedMaterial, AtlasMaterials.MaterialType.PartZ);
			gameObject.transform.localScale = new Vector3(icon.scale, icon.scale, 1f);
			TimeChallenge timeChallenge = challenge as TimeChallenge;
			if ((bool)timeChallenge)
			{
				TimeSpan timeSpan = TimeSpan.FromSeconds(timeChallenge.TimeLimit());
				string text = string.Format("{0:D2}:{1:D2}", timeSpan.Minutes, timeSpan.Seconds);
				TextMesh[] componentsInChildren = GetComponentsInChildren<TextMesh>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].text = text;
				}
			}
		}
	}

	public void SetChallenge(GoalChallenge challenge)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(challenge.Icon.icon);
		gameObject.transform.parent = base.transform;
		gameObject.transform.localPosition = challenge.Icon.position;
		gameObject.transform.localScale = new Vector3(challenge.Icon.scale, challenge.Icon.scale, 1f);
		Material sharedMaterial = gameObject.GetComponent<Renderer>().sharedMaterial;
		gameObject.GetComponent<Renderer>().sharedMaterial = AtlasMaterials.Instance.GetCachedMaterialInstance(sharedMaterial, AtlasMaterials.MaterialType.PartZ);
	}

	public void ShowSnoutReward(bool show = true, int count = 0, bool parentToParent = true)
	{
		Transform transform = base.transform.Find("SnoutReward");
		if (transform != null)
		{
			transform.gameObject.SetActive(show);
			if (show)
			{
				for (int i = 0; i < 5; i++)
				{
					Transform transform2 = transform.Find(string.Format("SnoutReward{0:00}", i + 1));
					if ((bool)transform2)
					{
						transform2.gameObject.SetActive(i < count);
					}
				}
			}
		}
		if (parentToParent)
		{
			transform.parent = transform.parent.parent;
		}
	}

	private void Update()
	{
		if (bGrowing)
		{
			if (animTimer > 0f)
			{
				base.transform.localScale += Vector3.one * Time.deltaTime;
				animTimer -= Time.deltaTime;
				return;
			}
			bGrowing = false;
			bShrinking = true;
			animTimer = 0.2f;
			GetComponent<Renderer>().enabled = false;
			m_succeededImage.GetComponent<Renderer>().enabled = true;
		}
		else
		{
			if (!bShrinking)
			{
				return;
			}
			if (animTimer > 0f)
			{
				if (base.transform.localScale.x - Time.deltaTime >= 1f)
				{
					base.transform.localScale -= Vector3.one * Time.deltaTime;
				}
				animTimer -= Time.deltaTime;
			}
			else
			{
				bShrinking = false;
				animTimer = 0f;
			}
		}
	}
}
