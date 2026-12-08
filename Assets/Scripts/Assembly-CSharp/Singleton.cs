using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
	protected static T instance;

	public static T Instance
	{
		get
		{
			if (instance == null)
			{
				instance = Object.FindAnyObjectByType<T>();
				if (!(instance == null))
				{
				}
			}
			return instance;
		}
	}

	public static bool IsInstantiated()
	{
		return instance;
	}

	protected void SetAsPersistant()
	{
		instance = this as T;
		Object.DontDestroyOnLoad(this);
	}
}
