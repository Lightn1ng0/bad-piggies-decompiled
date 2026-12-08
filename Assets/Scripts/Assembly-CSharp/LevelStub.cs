using UnityEngine;

public class LevelStub : MonoBehaviour
{
	private void Awake()
	{
		GameObject original = Singleton<GameManager>.Instance.CurrentLevelLoader().gameObject;
		Object.Instantiate(original);
		Object.Destroy(base.gameObject);
	}
}
