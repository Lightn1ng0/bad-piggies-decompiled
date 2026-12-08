using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class TimeManager : Singleton<TimeManager>
{
	private class Timer
	{
		public const string DATE = "date";

		private const float CHECK_INTERVAL = 60f;

		public string id;

		public DateTime date;

		private bool fired;

		private bool remove;

		private bool confirming;

		private bool confirmed;

		private float time;

		private float inited;

		private float lastCheck;

		public bool Fired
		{
			get
			{
				return fired;
			}
		}

		public bool Remove
		{
			get
			{
				return remove;
			}
		}

		public float FireTime
		{
			get
			{
				return time;
			}
		}

		public float TimeLeft
		{
			get
			{
				return inited + time - (float)Singleton<TimeManager>.Instance.TimeFromStart.TotalSeconds;
			}
		}

		public DateTime Date
		{
			get
			{
				return date;
			}
		}

		private bool CanCheck
		{
			get
			{
				return realtimeSinceStartup - (double)lastCheck > CHECK_INTERVAL;
			}
		}

		public event OnTimedOut onTimedOut;

		public Timer(string id, DateTime time, OnTimedOut onTimedOut, TimeManager timeMan)
		{
			confirmed = false;
			confirming = false;
			lastCheck = -CHECK_INTERVAL;
			this.id = id;
			DateTime localTarget = EnsureLocal(time);
			this.time = (float)localTarget.Subtract(timeMan.CurrentTime).TotalSeconds;
			inited = (float)timeMan.TimeFromStart.TotalSeconds;
			if (onTimedOut != null)
			{
				this.onTimedOut += onTimedOut;
			}
			date = localTarget;
			fired = false;
		}

		public bool Check()
		{
			if (TimeLeft < 0f && !confirming && !confirmed && CanCheck)
			{
				confirming = true;
				CheckLocalTime();
			}
			return !fired && this.onTimedOut != null && TimeLeft < 0f && confirmed;
		}

		public void Fire()
		{
			if (this.onTimedOut != null)
			{
				this.onTimedOut((int)(time - (float)Singleton<TimeManager>.Instance.TimeFromStart.TotalSeconds));
				fired = true;
			}
		}

		public void SetRemoved()
		{
			remove = true;
		}

		private void CheckLocalTime()
		{
			long nowLocalSeconds = DateTimeOffset.Now.ToUnixTimeSeconds() + Singleton<TimeManager>.Instance.GetTimeOffset();
			DateTime localNow = ConvertSeconds2DateTime(nowLocalSeconds);
			confirmed = localNow >= EnsureLocal(date);
			lastCheck = (float)realtimeSinceStartup;
			confirming = false;
		}
	}

	private struct SessionTimer
	{
		public float time;

		public object owner;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private OnTimerHandler m_onTimedOut;

		public event OnTimerHandler onTimedOut;

		public SessionTimer(float time, object owner, OnTimerHandler onTimedOut)
		{
			this = default(SessionTimer);
			this.time = time;
			this.owner = owner;
			this.onTimedOut += onTimedOut;
		}

		public void FireEvent()
		{
			if (this.onTimedOut != null)
			{
				this.onTimedOut();
			}
		}
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private OnInitializeHandler m_OnInitialize;

	private double sessionStart;

	private Dictionary<string, Timer> timers;

	private List<SessionTimer> sessionTimers;

	private long lastLocalTime;

	private int offset;

	private float lastLocalTimeCheck;

	private bool initialized;

	private static double m_realtimeSinceStartup;

	private const float MAX_UPDATE_RATE = 5f;

	private bool CanUpdate
	{
		get
		{
			return (float)Singleton<TimeManager>.Instance.TimeFromStart.TotalSeconds - lastLocalTimeCheck > MAX_UPDATE_RATE;
		}
	}

	public bool Initialized
	{
		get
		{
			return initialized;
		}
	}

	public long LastLocalTime
	{
		get
		{
			return lastLocalTime;
		}
	}

	public float LastLocalTimeCheck
	{
		get
		{
			return lastLocalTimeCheck;
		}
	}

	public TimeSpan TimeFromStart
	{
		get
		{
			return new TimeSpan(0, 0, (int)(realtimeSinceStartup - sessionStart));
		}
	}

	public DateTime CurrentTime
	{
		get
		{
			long seconds = DateTimeOffset.Now.ToUnixTimeSeconds() + offset;
			return ConvertSeconds2DateTime(seconds);
		}
	}

	public DateTime LocalTime
	{
		get
		{
			return DateTime.Now;
		}
	}

	public long CurrentEpochTime
	{
		get
		{
			return DateTimeOffset.Now.ToUnixTimeSeconds() + offset;
		}
	}

	public static double realtimeSinceStartup
	{
		get
		{
			return m_realtimeSinceStartup;
		}
	}

	public event OnInitializeHandler OnInitialize;

	private void Awake()
	{
		SetAsPersistant();
		sessionStart = realtimeSinceStartup;
		timers = new Dictionary<string, Timer>();
		sessionTimers = new List<SessionTimer>();
		lastLocalTime = DateTimeOffset.Now.ToUnixTimeSeconds();
		lastLocalTimeCheck = (float)TimeFromStart.TotalSeconds;
		offset = GetTimeOffset();
		Initialize();
	}

	private void Initialize()
	{
		if (initialized)
		{
			return;
		}
		initialized = true;
        OnInitialize?.Invoke();
    }

	private void Update()
	{
		m_realtimeSinceStartup += Time.unscaledDeltaTime;
		if (CanUpdate)
		{
			lastLocalTime = DateTimeOffset.Now.ToUnixTimeSeconds();
			lastLocalTimeCheck = (float)Singleton<TimeManager>.Instance.TimeFromStart.TotalSeconds;
		}
	}

	private int GetTimeOffset()
	{
		return 0;
	}

	private static DateTime EnsureLocal(DateTime date)
	{
		if (date.Kind == DateTimeKind.Local)
		{
			return date;
		}
		if (date.Kind == DateTimeKind.Utc)
		{
			return date.ToLocalTime();
		}
		return DateTime.SpecifyKind(date, DateTimeKind.Local);
	}

	public static DateTime ConvertSeconds2DateTime(long seconds)
	{
		return DateTimeOffset.FromUnixTimeSeconds(seconds).LocalDateTime;
	}

	public static long ConvertDateTime2Seconds(DateTime date)
	{
		DateTime localDate = EnsureLocal(date);
		DateTimeOffset localOffset = new DateTimeOffset(localDate);
		return localOffset.ToUnixTimeSeconds();
	}
}
