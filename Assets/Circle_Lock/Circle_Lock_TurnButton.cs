using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Circle_Lock_TurnButton : Trigger_Multy_Button_Base
{
    public GameObject MyCircle;
    protected override void OnDistroy()
    {
        base.OnDistroy();
        MyCircle.GetComponent<Circle_Lock>().Click = true;
    }
}
