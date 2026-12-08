public class NoChallenge : Challenge
{
	public override ChallengeType Type
	{
		get
		{
			return ChallengeType.DontUseParts;
		}
	}

	public override bool IsCompleted()
	{
		return true;
	}
}
