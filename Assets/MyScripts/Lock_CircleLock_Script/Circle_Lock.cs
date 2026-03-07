using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Circle_Lock : Trigger_Board
{
    public string[] MyColor = { "green", "blue", "yellow", "red" };
    public float aimTurn, nowTurn;//,accumulateTurn;
    protected override void Update()
    {
        base.Update();
        if(nowTurn< aimTurn)
        {
            float az = ((-nowTurn + aimTurn) * 0.1f);
            if (az > 0.01f)
            {
                this.transform.eulerAngles -= new Vector3(0, 0, az);
                nowTurn += az;
                //accumulateTurn += az;
                //if(accumulateTurn>=89f)
                //{
                //    accumulateTurn -= 90f;
                //}
            }
        }
    }
    protected override void OnClick()
    {
        Turn90();
    }
    private void Turn90()
	{
		Main_Controller.AudioManager.PlaySoundTurncircle();
		aimTurn += 90;
                    string a = MyColor[MyColor.Length - 1];
                    for(int i=MyColor.Length-1;i>0;i--)
                    {
                        MyColor[i] = MyColor[i-1];
                    }
                    MyColor[0] = a;
    }
}
