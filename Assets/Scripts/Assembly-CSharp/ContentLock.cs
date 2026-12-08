using UnityEngine;

public class ContentLock : MonoBehaviour
{
	public void Activate(bool forceLimit = false)
	{
		EpisodeButton component = transform.parent.GetComponent<EpisodeButton>();
		int index = component.Index;
		if (forceLimit)
		{
			OverrideButtonAction();
		}
		else
		{
			gameObject.SetActive(false);
		}
	}

	private void OverrideButtonAction()
	{
		Button component = transform.parent.GetComponent<Button>();
		if (component != null)
		{
			component.MethodToCall.SetMethod(gameObject.GetComponent<ContentLock>(), "ShowContentLimitNotification");
		}
	}
}
