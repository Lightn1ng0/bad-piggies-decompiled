using System;
using UnityEngine;

public class GridAnchor : MonoBehaviour
{
	public enum SnapSide
	{
		Top = 0,
		Bottom = 1,
		Left = 2,
		Right = 3
	}

	[SerializeField]
	private GridLayout2 grid;

	[SerializeField]
	private SnapSide snapToSide = SnapSide.Bottom;

	private void Awake()
	{
		OnUpdateLayout();
		if (grid != null)
		{
			GridLayout2 gridLayout = grid;
			gridLayout.onUpdateLayout = (Action)Delegate.Combine(gridLayout.onUpdateLayout, new Action(OnUpdateLayout));
		}
	}

	private void OnDestroy()
	{
		if (grid != null)
		{
			GridLayout2 gridLayout = grid;
			gridLayout.onUpdateLayout = (Action)Delegate.Remove(gridLayout.onUpdateLayout, new Action(OnUpdateLayout));
		}
	}

	private void OnUpdateLayout()
	{
		SnapSide snapSide = snapToSide;
		if (snapSide == SnapSide.Bottom)
		{
			base.transform.position = grid.transform.position + Vector3.down * (grid.VerticalGap * (float)grid.transform.childCount);
		}
	}
}
