using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Save_Position_Board : Trigger_Board
{
#if UNITY_EDITOR
	protected override void Add_ShowImage()
	{
		// 不再增加任何组件
	}
#endif
	protected override void Start()
	{
		base.Start();
		this.transform.position = SavedPosition;
	}
	public override string SetBoardGizmosText()
	{
		return "仅保存位置";
	}
}
