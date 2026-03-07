using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Board_Button : Trigger_Button_Base
{
	[SerializeField]
	public Trigger_Board MyBoard;
    public bool DisableOther;
    public bool EnableOther;
    public Mid_Cards_Control mid;

    protected override void OnClick() // 用来触发Board升起的Button，当点击时结束并触发下一个Button  注意：按钮的Click是OnDistroy!!!!
	{
		base.OnClick();
		if (MyBoard != null) MyBoard.Click = true;
    }
	protected override void OnDistroy() // 注意：按钮的Click是OnDistroy!!!!
	{
		base.OnDistroy();
		if (MyBoard != null) MyBoard.Distroy = true;
		//if(DisableOther)
		//{
		//	mid.DisableAll();
		//}
  //      if (EnableOther)
  //      {
  //          mid.EnableAll();
  //      }
    }
#if UNITY_EDITOR
	protected override void SetGizmosKind()
	{
		displayText = "有独立板子的按钮";
	}
	protected override void OnDrawGizmos()
	{
		base.OnDrawGizmos();
		if (Main_Controller.ShowRelationshipLine && MyBoard != null)
		{
			Gizmos.color = Color.red;
			if (Vector3.Equals(this.transform.position, MyBoard.transform.position))
			{
				Gizmos.DrawWireSphere(this.transform.position,
					2f);
			}
			else
			{
				Gizmos.DrawLine(this.transform.position,
					(this.transform.position + 8f * MyBoard.transform.position) / 9f);
				Gizmos.DrawWireSphere((this.transform.position + 8f * MyBoard.transform.position) / 9f,
					0.2f);
			}
		}
	}
#endif
}
