using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PPT_Board : Moving_Board
{
	[SerializeField] private PPT_maker MyPPT;
	protected override void EndForwardBehavior()
	{
		if (MyPPT != null)
		{
			MyPPT.start = true;
		}
	}
	protected override void EndBackwardBehavior()
	{
		if (MyPPT != null)
		{
			MyPPT.stop = true;
		}
	}
	public override string SetBoardGizmosText()
	{
		return "ª√µ∆∆¨∑≈”≥";
	}
}