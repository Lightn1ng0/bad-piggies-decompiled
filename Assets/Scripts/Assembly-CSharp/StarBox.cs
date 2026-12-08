using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

public class StarBox : OneTimeCollectable
{
	public delegate void Collected();

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Collected m_onCollected;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Collected m_onCollect;

	private static List<StarBox> starBoxes;

	public static List<StarBox> StarBoxes
	{
		get
		{
			return starBoxes;
		}
	}

	public static event Collected onCollected;

	public event Collected onCollect;

	static StarBox()
	{
		starBoxes = new List<StarBox>();
	}

	protected virtual void Awake()
	{
		starBoxes.Add(this);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		starBoxes.Remove(this);
	}

	public override bool IsDisabled()
	{
		return false;
	}

	protected override string GetNameKey()
	{
		string empty = string.Empty;
		if (base.transform.parent != null && base.transform.parent.name.Contains("FloatingStarBox"))
		{
			empty = base.transform.parent.name;
		}
		else if ((bool)base.transform.parent && base.transform.parent.name == "StarBoxes")
		{
			empty = base.name;
		}
		else
		{
			DisableGoal();
		}
		return empty;
	}

	public override void OnCollected()
	{
		int sandboxStarCollectCount = GameProgress.GetSandboxStarCollectCount(Singleton<GameManager>.Instance.CurrentSceneName, base.NameKey);
		if (sandboxStarCollectCount <= 1)
		{
			if (sandboxStarCollectCount < 1)
			{
				GameProgress.AddSandboxStar(Singleton<GameManager>.Instance.CurrentSceneName, base.NameKey);
			}
		}
		if (StarBox.onCollected != null)
		{
			StarBox.onCollected();
		}
		if (this.onCollect != null)
		{
			this.onCollect();
		}
	}
}
