using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Animation))]
public class SliderButtonMenu : MonoBehaviour
{
	[SerializeField]
	private float InitialButtonOffset = 3f;

	[SerializeField]
	private float ButtonGap = 2.5f;

	[SerializeField]
	private float AnimationLength = 0.25f;

	[SerializeField]
	private List<string> ButtonOrder = new List<string>();

	private string[] ComponentName = new string[4] { "x", "y", "z", "w" };

    private bool _curvesInitialized;

    private void OnEnable()
    {
        if (_curvesInitialized)
        {
            return;
        }

        int index = 0;
        foreach (string buttonName in ButtonOrder)
        {
            GameObject button = GameObject.Find(buttonName);
            if (button == null)
            {
                Debug.Log("Could not find slider button element '" + buttonName + "', ignoring ..");
                continue;
            }

            AddPositionCurves(button, index);
            AddRotationCurves(button, index);
            AddScaleCurves(button, index);
            index++;
        }

        _curvesInitialized = true;
    }

	private void AddPositionCurves(GameObject button, int index)
	{
		float num = InitialButtonOffset + ButtonGap * (float)index;
		Vector3 localPosition = button.transform.localPosition;
		Vector3 to = localPosition + Vector3.up * num;
		CreateCurve(button.name, "localPosition", localPosition, to);
	}

	private void AddRotationCurves(GameObject button, int index)
	{
		float num = Mathf.Sign(button.transform.position.x);
		Quaternion localRotation = button.transform.localRotation;
		Quaternion quaternion = localRotation * Quaternion.AngleAxis(num * -180f, Vector3.back);
		CreateCurve(button.name, "localRotation", quaternion, localRotation);
	}

	private void AddScaleCurves(GameObject button, int index)
	{
		Vector3 vector = Vector3.one * 0.1f;
		Vector3 to = Vector3.one * 0.8f;
		CreateCurve(button.name, "localScale", vector, to);
	}

	private void CreateCurve(string element, string baseProperty, Vector3 from, Vector3 to)
	{
		for (int i = 0; i < 3; i++)
		{
			string property = baseProperty + "." + ComponentName[i];
			CreateCurve(element, property, from[i], to[i]);
		}
	}

	private void CreateCurve(string element, string baseProperty, Quaternion from, Quaternion to)
	{
		for (int i = 0; i < 4; i++)
		{
			string property = baseProperty + "." + ComponentName[i];
			CreateCurve(element, property, from[i], to[i]);
		}
	}

	private void CreateCurve(string element, string property, float from, float to)
	{
		AnimationCurve curve = AnimationCurve.Linear(0f, from, AnimationLength, to);
		GetComponent<Animation>().clip.SetCurve(element, typeof(Transform), property, curve);
	}
}
