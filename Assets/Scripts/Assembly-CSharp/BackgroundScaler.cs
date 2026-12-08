using UnityEngine;

public class BackgroundScaler : MonoBehaviour
{
	[SerializeField]
	private float referenceAspect = 4f / 3f;

	private Vector3 originalScale;

	private void Awake()
	{
		originalScale = transform.localScale;
	}

	private void Update()
	{
		Camera hudCamera = WPFMonoBehaviour.hudCamera;
		if (hudCamera == null || referenceAspect <= 0f)
		{
			return;
		}

		float scaleFactor = hudCamera.aspect / referenceAspect;
		transform.localScale = new Vector3(originalScale.x * scaleFactor, originalScale.y, originalScale.z);
	}
}