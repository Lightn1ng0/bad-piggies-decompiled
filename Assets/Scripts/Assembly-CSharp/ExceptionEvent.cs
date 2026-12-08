public struct ExceptionEvent : EventManager.Event
{
	public string condition;

	public string stackTrace;

	public ExceptionEvent(string condition, string stackTrace)
	{
		this.condition = condition;
		this.stackTrace = stackTrace;
	}
}
