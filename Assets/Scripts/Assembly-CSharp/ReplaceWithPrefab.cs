using UnityEngine;

public class ReplaceWithPrefab : MonoBehaviour
{
	public GameObject prefab;

	private void Awake()
	{
		if (!(prefab == null))
		{
			GameObject gameObject = Object.Instantiate(prefab);
			gameObject.transform.parent = base.transform.parent;
			gameObject.transform.localPosition = base.transform.localPosition;
			gameObject.transform.localRotation = base.transform.localRotation;
			gameObject.transform.localScale = base.transform.localScale;
			Object.Destroy(base.gameObject);
		}
	}
}
