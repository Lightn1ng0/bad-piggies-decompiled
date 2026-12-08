using UnityEngine;

public class HideCosmeticButton : MonoBehaviour
{
    private void Awake()
    {
        gameObject.SetActive(PlayerPrefs.GetInt("Cosmetics") == 1);
    }
}
