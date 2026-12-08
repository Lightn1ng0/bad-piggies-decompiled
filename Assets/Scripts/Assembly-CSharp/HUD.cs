using UnityEngine.UI;
using UnityEngine;

public class HUD : WPFMonoBehaviour
{
	private void Start()
	{
		if ((bool)WPFMonoBehaviour.gameData.m_blueprintPrefab)
		{
			Transform transform = Object.Instantiate(WPFMonoBehaviour.gameData.m_blueprintPrefab, WPFMonoBehaviour.levelManager.StartingPosition, Quaternion.identity);
			transform.name = "BlueprintUI";
			transform.parent = WPFMonoBehaviour.levelManager.transform;
			if ((bool)WPFMonoBehaviour.levelManager.m_blueprintTexture)
			{
				transform.GetComponent<RawImage>().texture = WPFMonoBehaviour.levelManager.m_blueprintTexture;
			}
		}
	}
}
