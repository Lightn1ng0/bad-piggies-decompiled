using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InGameFlightMenu : WPFMonoBehaviour
{
	public class PartButtonOrder : IComparer<GadgetButton>
	{
		private float middle;

		public PartButtonOrder(float middle)
		{
			this.middle = middle;
		}

		public int Compare(GadgetButton obj1, GadgetButton obj2)
		{
			float placementOrder = middle;
			float placementOrder2 = middle;
			if ((bool)obj1)
			{
				placementOrder = obj1.PlacementOrder;
			}
			if ((bool)obj1)
			{
				placementOrder2 = obj2.PlacementOrder;
			}
			if (placementOrder < placementOrder2)
			{
				return -1;
			}
			if (placementOrder > placementOrder2)
			{
				return 1;
			}
			return 0;
		}
	}

	public Button superContraptionIndexButton;

	[SerializeField]
	private GameObject cheatButton1Star;

	[SerializeField]
	private GameObject cheatButton3Stars;

	[SerializeField]
	private GameObject editorButtons;

	[SerializeField]
	private GameObject snapshotButton;

	[SerializeField]
	private GameObject[] leftButtons;

	[SerializeField]
	private GadgetButtonList buttonList;

	public GadgetButtonList ButtonList
	{
		get
		{
			return buttonList;
		}
	}

	private void OnEnable()
	{
		if ((bool)WPFMonoBehaviour.levelManager && (bool)WPFMonoBehaviour.levelManager.ContraptionRunning)
		{
			SetGadgetButtonOrder(WPFMonoBehaviour.levelManager.ContraptionRunning.PartPlacements);
		}
		StartCoroutine(WaitEndOfAwake());
		snapshotButton.SetActive(false);
	}

	private IEnumerator WaitEndOfAwake()
	{
		yield return new WaitForEndOfFrame();
		GridLayout2 grid = leftButtons[0].transform.parent.GetComponent<GridLayout2>();
		if (grid != null)
		{
			grid.UpdateLayout();
		}
	}

	private void SetGadgetButtonOrder(List<Contraption.PartPlacementInfo> parts)
	{
		int num = 0;
		List<GadgetButton> buttons = buttonList.Buttons;
		for (int i = 0; i < buttons.Count; i++)
		{
			buttons[i].UpdateState();
			if (buttons[i].VisibilityCondition != null)
			{
				buttons[i].VisibilityCondition.UpdateState();
			}
			bool flag = false;
			for (int j = 0; j < parts.Count; j++)
			{
				if (CombinedTypeForGadgetButtonOrdering(parts[j].partType) == buttons[i].m_partType && parts[j].direction == buttons[i].m_direction)
				{
					buttons[i].PlacementOrder = j;
					if (parts[j].count > 0)
					{
						flag = true;
						num++;
					}
					break;
				}
			}
			buttons[i].Enabled = flag;
		}
		buttonList.Sort(new PartButtonOrder((float)num / 2f + ((num % 2 != 0) ? 0.5f : 0f)));
	}

	public static BasePart.PartType CombinedTypeForGadgetButtonOrdering(BasePart.PartType originalType)
	{
		BasePart.PartType partType = BasePart.BaseType(originalType);
		switch (partType)
		{
		case BasePart.PartType.EngineBig:
			partType = BasePart.PartType.Engine;
			break;
		case BasePart.PartType.EngineSmall:
			partType = BasePart.PartType.Engine;
			break;
		}
		return partType;
	}

	public void CompleteLevelWithThreeStars()
	{
	}

	public void CompleteLevelWithOneStar()
	{
	}
}
