using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SingletonSpawner : MonoBehaviour
{
	[SerializeField]
	private List<GameObject> m_commonSingletons;

	private static bool spawnDone;

	public static bool SpawnDone
	{
		get
		{
			return spawnDone;
		}
	}

	private void Awake()
	{
		Initialize();
	}

	private void Initialize()
	{
		if (spawnDone)
		{
			return;
		}
		Application.targetFrameRate = 60;
		foreach (GameObject commonSingleton in m_commonSingletons)
		{
			if (!GameObject.Find(commonSingleton.name))
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(commonSingleton);
				gameObject.name = commonSingleton.name;
				gameObject.SetActive(true);
			}
		}
		spawnDone = true;
	}
}
