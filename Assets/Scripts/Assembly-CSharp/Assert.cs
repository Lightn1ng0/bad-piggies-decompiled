using System.Diagnostics;
using UnityEngine;

public class Assert : MonoBehaviour
{
	public static bool IsValid(Object objectToCheck, string objectName)
	{
		if ((bool)objectToCheck)
		{
			return true;
		}
		Debug.Break();
		return false;
	}

	public static void ErrorBreak(string message)
	{
		Debug.Break();
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void Check(bool condition, string errorMessage)
	{
		if (!condition)
		{
			Debug.Break();
		}
	}
}
