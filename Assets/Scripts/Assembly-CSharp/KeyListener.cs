using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

public class KeyListener : Singleton<KeyListener>
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<KeyCode> m_keyPressed;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<KeyCode> m_keyReleased;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<KeyCode> m_keyHold;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<float> m_mouseWheel;

	public List<KeyCode> m_hotkeys;

	private List<object> m_focusQueue = new List<object>();

	private static int focusCount;

	public static event Action<KeyCode> keyPressed;

	public static event Action<KeyCode> keyReleased;

	public static event Action<KeyCode> keyHold;

	public static event Action<float> mouseWheel;

	public void GrabFocus(object obj)
	{
		focusCount++;
		m_focusQueue.Add(obj);
	}

	public void ReleaseFocus(object obj)
	{
		focusCount--;
		m_focusQueue.Remove(obj);
	}

	private bool HasFocus(object obj)
	{
		return m_focusQueue[m_focusQueue.Count - 1] == obj;
	}

	private void InvokeDelegates<T>(Action<T> multicastDelegate, T arg)
	{
		Delegate[] invocationList = multicastDelegate.GetInvocationList();
		if (m_focusQueue.Count == 0)
		{
			Delegate[] array = invocationList;
			foreach (Delegate obj in array)
			{
				((Action<T>)obj)(arg);
			}
			return;
		}
		Delegate[] array2 = invocationList;
		foreach (Delegate obj2 in array2)
		{
			if (HasFocus(obj2.Target))
			{
				((Action<T>)obj2)(arg);
				break;
			}
		}
	}

	private void Update()
	{
		if (!Singleton<GuiManager>.Instance.IsEnabled)
		{
			return;
		}
		if (KeyListener.keyPressed != null || KeyListener.keyReleased != null || KeyListener.keyHold != null)
		{
			for (int i = 0; i < m_hotkeys.Count; i++)
			{
				KeyCode keyCode = m_hotkeys[i];
				if (Input.GetKeyUp(keyCode) && KeyListener.keyReleased != null)
				{
					InvokeDelegates(KeyListener.keyReleased, keyCode);
				}
				if (Input.GetKeyDown(keyCode) && KeyListener.keyPressed != null)
				{
					InvokeDelegates(KeyListener.keyPressed, keyCode);
				}
				if (Input.GetKey(keyCode) && KeyListener.keyHold != null)
				{
					InvokeDelegates(KeyListener.keyHold, keyCode);
				}
			}
		}
		if (KeyListener.mouseWheel != null)
		{
			float axisRaw = Input.GetAxisRaw("Mouse ScrollWheel");
			if (axisRaw != 0f)
			{
				InvokeDelegates(KeyListener.mouseWheel, axisRaw);
			}
		}
	}

	private void Awake()
	{
		SetAsPersistant();
	}
}
