using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mid_Cards_Control : MonoBehaviour
{
	public Trigger_Multy_Button_Base[] Cards;
	public Moving_Board[] Boards;
	public void DisableAll()
    {
        foreach (Trigger_Multy_Button_Base a in Cards)
        {
            a.DISABLE = true;
        }
    }
    public void EnableAll()
    {
        foreach (Trigger_Multy_Button_Base a in Cards)
        {
            a.DISABLE = false;
        }
    }
	public void Close()
	{
		//foreach (Moving_Board a in Boards)
		//{
		//	a.DISABLE = true;
		//	a.Distroy = true;
		//}
		//EnableAll();
		foreach (Trigger_Multy_Button_Base a in Cards)
		{
			a.Distroy = true;
		}
		DisableAll();
	}
}
