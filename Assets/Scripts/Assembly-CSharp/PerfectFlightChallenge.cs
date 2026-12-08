public class PerfectFlightChallenge : Challenge
{
	public override ChallengeType Type
	{
		get
		{
			return ChallengeType.PerfectFlight;
		}
	}

	public override bool IsCompleted()
	{
		if (!WPFMonoBehaviour.levelManager.ContraptionRunning)
		{
			return false;
		}
		return !WPFMonoBehaviour.levelManager.ContraptionRunning.IsBroken();
	}
}
