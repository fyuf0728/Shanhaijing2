using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Circle_Lock_Win : Trigger_Multy_Button_Base
{
    public Circle_Lock_Line[] c;
    public bool Win;
    private bool startWin;
    public bool IsWin()
    {
        foreach (Circle_Lock_Line child in c)
        {
            if (child.On == false)
            {
                return false;
            }
        }
        return true;
    }
    protected override void Update()
    {
        base.Update();
        if (Win == false && IsWin() == true&& startWin==false)
        {
            startWin = true;
            StartCoroutine("StartWin");
        }
    }
    IEnumerator StartWin()
    {
        float startTime = Time.time;
        while(Time.time-startTime<1.6f)
        {
            //Debug.Log(Time.time - startTime);
            if(IsWin()!=true)
            {
                startWin = false;
                break;
            }
            yield return null;
        }
        if(startWin != false)
        {
            Win = true;
            Click = true;
        }
    }
    protected override void OnClick()
    {
        if (Win||Main_Controller.LockIsWin)
        {
            Click = false;
            Distroy = true;
            return;
        }
        base.OnClick();
    }
}
