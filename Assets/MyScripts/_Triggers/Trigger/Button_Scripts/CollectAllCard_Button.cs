using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;

public class CollectAllCard_Button : Trigger_Button_Base
{
    public Moving_Board[] Cards;
    public bool End;
    public bool DestroyOrClick;
    protected override void Update()
    {
        base.Update();
        if(End==false)
           {
            bool flag = true;
            foreach(Moving_Board a in Cards)
            {
                if(a.HasClicked==false)
                {
                    flag = false;
                    break;
                }
            }
            if (flag == true)
            {
                if (DestroyOrClick) Distroy = true;
                else Click = true;
                End = true;
            }
        }
	}
	protected override void SetGizmosKind()
	{
		displayText = "收集卡牌达成条件按钮";
	}
}
