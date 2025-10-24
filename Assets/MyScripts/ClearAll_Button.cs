using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class ClearAll_Button : Trigger_Multy_Button_Base
{
	private List<Trigger_Multy_Button_Base> getAllButtonInTransform(GameObject obj)
	{
		if (obj == null) return null;
		List<Trigger_Multy_Button_Base> newlist = new List<Trigger_Multy_Button_Base>();
		foreach (Transform child in obj.transform)
		{
			if(child.GetComponent<Trigger_Multy_Button_Base>())
			{
				newlist.Add(child.GetComponent<Trigger_Multy_Button_Base>());
				Debug.Log("NewList Add Button " + child.name);
			}
			newlist=SmartAdd (newlist,getAllButtonInTransform(child.gameObject));
		}
		return newlist;
	}
	static private List<Trigger_Multy_Button_Base> SmartAdd(List<Trigger_Multy_Button_Base>a, List<Trigger_Multy_Button_Base> b)
	{
		if (a == null && b == null) return null;
		if (a == null) return b;
		if (b == null) return a;
		List<Trigger_Multy_Button_Base> c = a;
		foreach(Trigger_Multy_Button_Base child in b)
		{
			c.Add(child);
		}
		return c;
	}
	protected override void OnClick()
	{
		base.OnClick();
		Transform[] allChildren = transform.GetComponentsInChildren<Transform>();
		List<Trigger_Multy_Button_Base> childButtons = getAllButtonInTransform(this.gameObject);
		foreach (Trigger_Multy_Button_Base child in childButtons)
		{
			child.GetComponent<Trigger_Multy_Button_Base>().DestroyWithoutNext = true;
			child.GetComponent<Trigger_Multy_Button_Base>().Distroy = true;
		}
	}
}
