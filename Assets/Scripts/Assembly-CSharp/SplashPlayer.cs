using System.Collections;
using UnityEngine;

public class SplashPlayer : MonoBehaviour
{
	[SerializeField]
	private GameObject singletonSpawnerPrefab;

	[SerializeField] private Renderer _splashRenderer;
	[SerializeField] private Material[] _splashMaterials;
	[SerializeField] private GameObject _hdBadge;

	private IEnumerator Start()
	{
		_splashRenderer.sharedMaterial = _splashMaterials[PlayerPrefs.GetInt("newsplash")];
		_hdBadge.SetActive(PlayerPrefs.GetInt("HDBADGE") == 1);

		Instantiate(singletonSpawnerPrefab);
		while (!SingletonSpawner.SpawnDone)
		{
			yield return null;
		}
		StartSplash();
	}

	private void StartSplash()
	{
		SplashScreenSequence original = Resources.Load<SplashScreenSequence>(string.Format("Splashes/Sequences/SplashSequence_{0}", GameProgress.GetBool("HDBADGE") ? "Ipad" : "Iphone"));
		Instantiate(original);
	}
}
