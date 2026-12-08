using System.Collections.Generic;
using UnityEngine;

public class SuperGlueVisualization : WPFMonoBehaviour
{
	[SerializeField]
	[HideInInspector]
	private Glue.Type m_currentGlue;

	public Glue.Type CurrentGlue
	{
		get
		{
			return m_currentGlue;
		}
	}

	private bool IsPartTypeRequireGlue(BasePart.PartType type)
	{
		return type == BasePart.PartType.WoodenFrame || type == BasePart.PartType.MetalFrame;
	}

	private void AddSuperGlueSprite(Glue glue, Glue.Direction dir, Glue.Type type)
	{
		Vector3 zero = Vector3.zero;
		float num = 0.5f;
		float x = zero.x;
		float num2;
		switch (dir)
		{
		case Glue.Direction.Left:
			num2 = 0f - num;
			break;
		case Glue.Direction.Right:
			num2 = num;
			break;
		default:
			num2 = 0f;
			break;
		}
		zero.x = x + num2;
		float y = zero.y;
		float num3;
		switch (dir)
		{
		case Glue.Direction.Down:
			num3 = 0f - num;
			break;
		case Glue.Direction.Up:
			num3 = num;
			break;
		default:
			num3 = 0f;
			break;
		}
		zero.y = y + num3;
		zero.z -= 0.01f;
		Quaternion rotation = Quaternion.AngleAxis((dir != Glue.Direction.Up && dir != Glue.Direction.Down) ? 0f : 90f, Vector3.back);
		if (type == Glue.Type.Regular || type != Glue.Type.Alien)
		{
			GameObject gameObject = Object.Instantiate(WPFMonoBehaviour.gameData.m_glueSprite, glue.transform.position + zero, rotation);
			gameObject.transform.parent = glue.transform;
		}
		else
		{
			GameObject gameObject2 = Object.Instantiate(WPFMonoBehaviour.gameData.m_alienGlueSprite, glue.transform.position + zero, rotation);
			gameObject2.transform.parent = glue.transform;
		}
		glue.m_GlueDirectionMask |= (int)dir;
	}

	private void CheckSideAndAppendGlue(BasePart partWithGlue, BasePart anotherPart, Glue.Direction dir, Glue.Type type)
	{
		bool flag = dir == Glue.Direction.Up || dir == Glue.Direction.Down;
		bool flag2 = dir == Glue.Direction.Left || dir == Glue.Direction.Right;
		Glue component = partWithGlue.GetComponent<Glue>();
		if ((bool)anotherPart)
		{
			Glue component2 = anotherPart.GetComponent<Glue>();
			BasePart.JointConnectionDirection jointConnectionDirection = anotherPart.GetJointConnectionDirection();
			bool flag3 = (BasePart.IsDirection(jointConnectionDirection) && Glue.OppositeGlueDir(BasePart.ConvertDirection(jointConnectionDirection)) == dir) || (flag && jointConnectionDirection == BasePart.JointConnectionDirection.UpAndDown) || (flag2 && jointConnectionDirection == BasePart.JointConnectionDirection.LeftAndRight) || (jointConnectionDirection == BasePart.JointConnectionDirection.Any && anotherPart.GetJointConnectionType() != BasePart.JointConnectionType.None);
			if (((uint)component.m_GlueDirectionMask & (uint)dir) == 0)
			{
				if ((bool)component2)
				{
					if (((uint)component2.m_GlueDirectionMask & (uint)Glue.OppositeGlueDir(dir)) == 0)
					{
						AddSuperGlueSprite(component, dir, type);
					}
				}
				else if (IsPartTypeRequireGlue(anotherPart.m_partType) || flag3)
				{
					AddSuperGlueSprite(component, dir, type);
				}
				else
				{
					RemoveSuperGlueSprite(component, dir);
				}
			}
			else if (!IsPartTypeRequireGlue(anotherPart.m_partType) && !flag3)
			{
				RemoveSuperGlueSprite(component, dir);
			}
		}
		else if (!anotherPart && ((uint)component.m_GlueDirectionMask & (uint)dir) != 0)
		{
			RemoveSuperGlueSprite(component, dir);
		}
	}

	public void ShowSuperGlue(Contraption contraption, Glue.Type type)
	{
		List<BasePart> parts = contraption.Parts;
		if (type == Glue.Type.None || type == Glue.Type.Undefined)
		{
			return;
		}
		if (m_currentGlue != Glue.Type.None || m_currentGlue != type)
		{
			RemoveSuperGlue(contraption);
		}
		m_currentGlue = type;
		foreach (BasePart item in parts)
		{
			if ((bool)item && IsPartTypeRequireGlue(item.m_partType))
			{
				BasePart anotherPart = contraption.FindPartAt(item.m_coordX - 1, item.m_coordY);
				BasePart anotherPart2 = contraption.FindPartAt(item.m_coordX + 1, item.m_coordY);
				BasePart anotherPart3 = contraption.FindPartAt(item.m_coordX, item.m_coordY - 1);
				BasePart anotherPart4 = contraption.FindPartAt(item.m_coordX, item.m_coordY + 1);
				Glue component = item.GetComponent<Glue>();
				if (!component)
				{
					component = item.gameObject.AddComponent<Glue>();
				}
				CheckSideAndAppendGlue(item, anotherPart, Glue.Direction.Left, type);
				CheckSideAndAppendGlue(item, anotherPart2, Glue.Direction.Right, type);
				CheckSideAndAppendGlue(item, anotherPart4, Glue.Direction.Up, type);
				CheckSideAndAppendGlue(item, anotherPart3, Glue.Direction.Down, type);
			}
		}
	}

	private void RemoveSuperGlueSprite(Glue glue, Glue.Direction dir)
	{
		m_currentGlue = Glue.Type.None;
		if (!glue || ((uint)glue.m_GlueDirectionMask & (uint)dir) == 0)
		{
			return;
		}
		int childCount = glue.gameObject.transform.childCount;
		int num = childCount;
		while (--num >= 0)
		{
			GameObject gameObject = glue.gameObject.transform.GetChild(num).gameObject;
			if (!gameObject.name.StartsWith(WPFMonoBehaviour.gameData.m_glueSprite.name) && !gameObject.name.StartsWith(WPFMonoBehaviour.gameData.m_alienGlueSprite.name))
			{
				continue;
			}
			switch (dir)
			{
			case Glue.Direction.Left:
				if (gameObject.transform.localPosition.x < 0f)
				{
					Object.DestroyImmediate(gameObject);
				}
				break;
			case Glue.Direction.Right:
				if (gameObject.transform.localPosition.x > 0f)
				{
					Object.DestroyImmediate(gameObject);
				}
				break;
			case Glue.Direction.Up:
				if (gameObject.transform.localPosition.y > 0f)
				{
					Object.DestroyImmediate(gameObject);
				}
				break;
			case Glue.Direction.Down:
				if (gameObject.transform.localPosition.y < 0f)
				{
					Object.DestroyImmediate(gameObject);
				}
				break;
			}
		}
		glue.m_GlueDirectionMask &= (int)(~dir);
	}

	public void RemoveSuperGlue(Contraption contraption)
	{
		List<BasePart> parts = contraption.Parts;
		foreach (BasePart item in parts)
		{
			if (!item || !IsPartTypeRequireGlue(item.m_partType))
			{
				continue;
			}
			Glue component = item.GetComponent<Glue>();
			if (!component)
			{
				continue;
			}
			int childCount = item.gameObject.transform.childCount;
			int num = childCount;
			while (--num >= 0)
			{
				GameObject gameObject = item.gameObject.transform.GetChild(num).gameObject;
				if (gameObject.name.StartsWith(WPFMonoBehaviour.gameData.m_glueSprite.name) || gameObject.name.StartsWith(WPFMonoBehaviour.gameData.m_alienGlueSprite.name))
				{
					Object.DestroyImmediate(gameObject);
				}
			}
			Object.DestroyImmediate(component);
		}
	}

	public static bool ContraptionHasGluedParts(Contraption contraption)
	{
		return contraption.Parts.Find((BasePart x) => x.GetComponent<Glue>() != null) != null;
	}
}
