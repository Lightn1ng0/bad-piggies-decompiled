using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

public class LevelLoadedNotifier : MonoBehaviour
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action m_OnLevelLoaded;

	public static event Action OnLevelLoaded;

	private void Start()
	{
		LevelLoadedNotifier.OnLevelLoaded();
		UnityEngine.Object.Destroy(base.gameObject);
	}

	static LevelLoadedNotifier()
	{
		LevelLoadedNotifier.OnLevelLoaded = delegate
		{
		};
	}
}
