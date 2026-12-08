using UnityEngine;

public class PartSecret : MonoBehaviour
{
	public Camera gameCamera;

	public string key = "Secret";

	public int secretTapCount = 3;

	public BasePart partToUnlock;

	public Animation onTapAnimation;

	public ParticleSystem collectEffect;

	private void Awake()
	{
		if (GameProgress.GetBool(key))
		{
			Object.Destroy(gameObject);
		}
	}

	private void Start()
	{
		if (gameCamera == null)
		{
			gameCamera = WPFMonoBehaviour.mainCamera;
		}
	}

	private void Update()
	{
		if (gameCamera == null)
		{
			return;
		}

		Vector3 pointerPosition = Vector3.zero;
		bool pointerPressed = false;

		if (Input.GetMouseButtonDown(0))
		{
			pointerPosition = Input.mousePosition;
			pointerPressed = true;
		}
		else
		{
			for (int i = 0; i < Input.touchCount; i++)
			{
				Touch touch = Input.GetTouch(i);
				if (touch.phase == TouchPhase.Began)
				{
					pointerPosition = touch.position;
					pointerPressed = true;
					break;
				}
			}
		}

		if (!pointerPressed)
		{
			return;
		}

		Ray ray = gameCamera.ScreenPointToRay(pointerPosition);
		int layerMask = 1 << LayerMask.NameToLayer("Default");
		RaycastHit hitInfo;
		if (Physics.Raycast(ray, out hitInfo, float.MaxValue, layerMask) && hitInfo.transform == transform)
		{
			if ((bool)onTapAnimation)
			{
				onTapAnimation.Play();
			}
			secretTapCount--;
			if (secretTapCount == 0)
			{
				SetSecret();
			}
		}
	}

	public void SetSecret()
	{
		GameProgress.SetBool(key, true);
		UnityEngine.Debug.Log(key + " set");
		Collect();
	}

	private void Collect()
	{
		if (partToUnlock != null)
		{
			CustomizationManager.UnlockPart(partToUnlock, "secret");
		}
		if (collectEffect != null)
		{
			collectEffect.Emit(5);
		}
		MeshRenderer[] componentsInChildren = GetComponentsInChildren<MeshRenderer>();
		if (componentsInChildren != null && componentsInChildren.Length > 0)
		{
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].enabled = false;
			}
		}
	}
}