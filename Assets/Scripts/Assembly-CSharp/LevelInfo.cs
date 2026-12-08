using System.Collections.Generic;

public class LevelInfo
{
	public static bool IsNormalEpisode(int episodeIndex)
	{
		return episodeIndex >= 0 && episodeIndex < Singleton<GameManager>.Instance.gameData.m_episodeLevels.Count;
	}

	public static bool ValidLevelIndex(int episodeIndex, int levelIndex)
	{
		List<string> levelNames = GetLevelNames(episodeIndex);
		return levelIndex >= 0 && levelIndex < levelNames.Count;
	}

	public static bool IsStarLevel(int episodeIndex, int levelIndex)
	{
		return (levelIndex + 1) % 5 == 0;
	}

	public static void GetStarLevelStars(int episodeIndex, int levelIndex, out int current, out int limit)
	{
		List<string> levelNames = GetLevelNames(episodeIndex);
		current = 0;
		for (int i = 1; i < 5; i++)
		{
			current += GameProgress.GetInt(levelNames[levelIndex - i] + "_stars");
		}
		limit = GetStarLevelLimit(episodeIndex, levelIndex);
	}

	public static int GetStarLevelLimit(int episodeIndex, int levelIndex)
	{
		int index = levelIndex / 5;
		Episode episodeData = GetEpisodeData(episodeIndex);
		return episodeData.StarLevelLimits[index];
	}

	public static int GetStars(int episodeIndex, int levelIndex)
	{
		List<string> levelNames = GetLevelNames(episodeIndex);
		return GameProgress.GetInt(levelNames[levelIndex] + "_stars");
	}

	public static bool IsLevelUnlocked(int episodeIndex, int levelIndex)
	{
		bool isStarLevel = IsStarLevel(episodeIndex, levelIndex);

		if (GameProgress.AllLevelsUnlocked() || levelIndex == 0)
		{
			return true;
		}

		if (isStarLevel)
		{
			int current;
			int limit;

			GetStarLevelStars(episodeIndex, levelIndex, out current, out limit);

			return current >= limit;
		}

		int previousIndex = PreviousNormalLevelIndex(episodeIndex, levelIndex);
		List<string> levelNames = GetLevelNames(episodeIndex);

		return GameProgress.IsLevelCompleted(levelNames[previousIndex]);
	}

	public static bool IsLevelCompleted(int episodeIndex, int levelIndex)
	{
		List<string> levelNames = GetLevelNames(episodeIndex);
		return GameProgress.IsLevelCompleted(levelNames[levelIndex]);
	}

	public static List<string> GetLevelNames(int episodeIndex)
	{
		List<string> list = new List<string>();
		List<EpisodeLevelInfo> levelInfos = GetEpisodeData(episodeIndex).LevelInfos;
		for (int i = 0; i < levelInfos.Count; i++)
		{
			list.Add(levelInfos[i].sceneName);
		}
		return list;
	}

	public static int PreviousNormalLevelIndex(int episodeIndex, int levelIndex)
	{
		return (!IsStarLevel(episodeIndex, levelIndex - 1)) ? (levelIndex - 1) : (levelIndex - 2);
	}

	private static Episode GetEpisodeData(int episodeIndex)
	{
		return Singleton<GameManager>.Instance.gameData.m_episodeLevels[episodeIndex];
	}
}
