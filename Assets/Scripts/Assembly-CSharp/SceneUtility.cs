using UnityEngine;

public class SceneUtility
{
	public static T FindComponent<T>(string objectName) where T : Component
	{
		GameObject gameObject = GameObject.Find(objectName);
		if ((bool)gameObject)
		{
			return gameObject.GetComponent<T>();
		}
		return (T)null;
	}
}
