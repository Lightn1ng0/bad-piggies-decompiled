using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;

public class ExternalMessageManager : Singleton<ExternalMessageManager>
{
	public delegate void ExternalAppMessageReceived(string message);

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static ExternalAppMessageReceived m_onExternalAppMessageReceived;

	public static event ExternalAppMessageReceived onExternalAppMessageReceived;

	public void OnMessageReceived(string message)
	{
		if (ExternalMessageManager.onExternalAppMessageReceived != null)
		{
			ExternalMessageManager.onExternalAppMessageReceived(message);
		}
	}

	private void Awake()
	{
		SetAsPersistant();
	}
}
