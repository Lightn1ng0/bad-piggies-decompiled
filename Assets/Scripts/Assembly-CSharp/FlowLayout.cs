using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FlowLayout : MonoBehaviour
{
	public enum Direction
	{
		LeftToRight = 0,
		RightToLeft = 1,
		TopToBottom = 2,
		BottomToTop = 3,
		CenterHorizontal = 4,
		CenterVertical = 5
	}

	[SerializeField]
	private Direction m_direction;

	[SerializeField]
	private float m_gap;

	[SerializeField]
	private List<GameObject> m_order;

	private void Start()
	{
		foreach (Transform item in base.transform)
		{
		}
		Layout();
	}

	public void removeButton(GameObject button)
	{
		m_order.Remove(button);
		Object.Destroy(button);
	}

	public void Layout()
	{
		Vector3 vector = GetDirectionVector(m_direction) * m_gap;
		Vector3 zero = Vector3.zero;
		if (m_direction == Direction.CenterHorizontal)
		{
			int num = m_order.Count((GameObject x) => x.activeSelf);
			zero.x = (float)(-(num - 1)) * m_gap / 2f;
		}
		else if (m_direction == Direction.CenterVertical)
		{
			int num2 = m_order.Count((GameObject x) => x.activeSelf);
			zero.y = (float)(num2 - 1) * m_gap / 2f;
		}
		foreach (GameObject item in m_order)
		{
			if (item.activeSelf)
			{
				item.transform.localPosition = zero;
				zero += vector;
			}
		}
	}

	private static Vector3 GetDirectionVector(Direction direction)
	{
		switch (direction)
		{
		case Direction.LeftToRight:
		case Direction.CenterHorizontal:
			return Vector3.right;
		case Direction.RightToLeft:
			return Vector3.left;
		case Direction.TopToBottom:
		case Direction.CenterVertical:
			return Vector3.down;
		default:
			return Vector3.up;
		}
	}
}
