using System;
using System.Diagnostics;
using UnityEngine;

public class Debug
{
	public static bool isDebugBuild
	{
		get
		{
			return UnityEngine.Debug.isDebugBuild;
		}
	}

	public static void Break()
	{
		UnityEngine.Debug.Break();
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void DrawRay(Vector3 start, Vector3 dir)
	{
		UnityEngine.Debug.DrawRay(start, dir);
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void DrawRay(Vector3 start, Vector3 dir, Color color, float duration = 0f, bool depthTest = true)
	{
		UnityEngine.Debug.DrawRay(start, dir, color, duration, depthTest);
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void DrawLine(Vector3 start, Vector3 dir)
	{
		UnityEngine.Debug.DrawLine(start, dir);
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void DrawLine(Vector3 start, Vector3 dir, Color color, float duration = 0f, bool depthTest = true)
	{
		UnityEngine.Debug.DrawLine(start, dir, color, duration, depthTest);
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void Log(object message)
	{
		if (isDebugBuild)
		{
			UnityEngine.Debug.Log(message);
		}
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void Log(string format, params object[] parameters)
	{
		if (isDebugBuild)
		{
			if (parameters.Length == 1 && parameters[0] is UnityEngine.Object)
			{
				UnityEngine.Debug.Log(format, parameters[0] as UnityEngine.Object);
			}
			else
			{
				UnityEngine.Debug.Log(string.Format(format, parameters));
			}
		}
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void LogWarning(object message)
	{
		if (isDebugBuild)
		{
			UnityEngine.Debug.LogWarning(message);
		}
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void LogWarning(string format, params object[] parameters)
	{
		if (parameters.Length == 1 && parameters[0] is UnityEngine.Object)
		{
			UnityEngine.Debug.LogWarning(format, parameters[0] as UnityEngine.Object);
		}
		else
		{
			UnityEngine.Debug.LogWarning(string.Format(format, parameters));
		}
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void LogError(object message)
	{
		UnityEngine.Debug.LogError(message);
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void LogError(string format, params object[] parameters)
	{
		if (parameters.Length == 1 && parameters[0] is UnityEngine.Object)
		{
			UnityEngine.Debug.LogError(format, parameters[0] as UnityEngine.Object);
		}
		else
		{
			UnityEngine.Debug.LogError(string.Format(format, parameters));
		}
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void LogException(Exception exception)
	{
		if (isDebugBuild)
		{
			UnityEngine.Debug.LogException(exception);
		}
	}
}
