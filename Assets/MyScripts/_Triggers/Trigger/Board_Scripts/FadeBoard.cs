using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FadeBoard : Trigger_Board
{
	protected override void OnClick()
	{
		base.OnClick();
		if (OKTime == false) return;
		this.GetComponent<Show_Image>().OnFromInvisible = true;

		//接下来是Think Bubble Line Renderer的特判
		if (this.GetComponent<ThinkBubble>() != null) this.GetComponent<ThinkBubble>().enabled = true;
		if (this.GetComponent<LineRenderer>() != null) this.GetComponent<LineRenderer>().enabled = true;

		if (this.GetComponent<Light_Random>() != null) // 特判有灯的情况
		{
			if (this.GetComponent<Trigger_Button_Base>()!=null&&this.GetComponent<Trigger_Button_Base>().DISABLE)
				this.GetComponent<Light_Random>().Off = true;
			else this.GetComponent<Light_Random>().Off = false;
		}
	}
	protected override void OnDistroy()
	{
		base.OnDistroy();
		if (OKTime == false) return;
		this.GetComponent<Show_Image>().OffFromVisible = true;

		if (this.GetComponent<Trigger_Button_Base>() != null)
			this.GetComponent<Trigger_Button_Base>().GetReady(); //退场动画保护
		foreach (Transform child in this.transform)
		{
			if (child.GetComponent<Trigger_Button_Base>() != null)
				child.GetComponent<Trigger_Button_Base>().GetReady(); //退场动画保护
		}

		//接下来是Think Bubble Line Renderer的特判
		if (this.GetComponent<ThinkBubble>() != null) this.GetComponent<ThinkBubble>().enabled = false;
		if (this.GetComponent<LineRenderer>() != null) this.GetComponent<LineRenderer>().enabled = false;

		if (this.GetComponent<Light_Random>() != null) // 特判有灯的情况
		{
			this.GetComponent<Light_Random>().Off = true;
		}

		StartCoroutine(waitToDestroy());
	}
	protected override void OnDistroyChangePosition()
	{
		// 不进行返回，返回留到wait后
	}
	IEnumerator waitToDestroy()
	{
		yield return new WaitForSeconds(0.2f);
		while (this.GetComponent<Show_Image>().Completed == false)
			yield return null;

		base.OnDistroyChangePosition();
	}
	public override string SetBoardGizmosText()
	{
		return "淡入淡出";
	}
}
