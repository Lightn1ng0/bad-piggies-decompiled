using UnityEngine;

public class Glue : MonoBehaviour
{
	public enum Direction
	{
		Left = 1,
		Right = 2,
		Up = 4,
		Down = 8
	}

	public enum Type
	{
		Undefined = 0,
		None = 1,
		Regular = 2,
		Alien = 3
	}

	private static readonly int[] glue2part = new int[9] { 0, 2, 0, 0, 1, 0, 0, 0, 3 };

	public int m_GlueDirectionMask;

	public static Direction OppositeGlueDir(Direction dir)
	{
		int result;
		switch (dir)
		{
		case Direction.Left:
		case Direction.Right:
			return (dir != Direction.Left) ? Direction.Left : Direction.Right;
		case Direction.Up:
			result = 8;
			break;
		default:
			result = 4;
			break;
		}
		return (Direction)result;
	}

	public static Direction OppositeGlueDir(BasePart.Direction dir)
	{
		int result;
		switch (dir)
		{
		case BasePart.Direction.Right:
		case BasePart.Direction.Left:
			return (dir != BasePart.Direction.Left) ? Direction.Left : Direction.Right;
		case BasePart.Direction.Up:
			result = 8;
			break;
		default:
			result = 4;
			break;
		}
		return (Direction)result;
	}

	public static BasePart.Direction ToBasePartDirection(Direction dir)
	{
		return (BasePart.Direction)glue2part[(int)dir];
	}
}
