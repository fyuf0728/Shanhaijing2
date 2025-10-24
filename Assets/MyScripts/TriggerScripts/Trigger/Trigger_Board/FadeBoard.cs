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
	}
	protected override void OnDistroy()
	{
		base.OnDistroy();
		if (OKTime == false) return;
		this.GetComponent<Show_Image>().OffFromVisible = true;
		StartCoroutine(wait());
	}
	protected override void OnDistroyChangePosition()
	{
		// 不进行返回，返回留到wait后
	}
	IEnumerator wait()
	{
		yield return new WaitForSeconds(0.2f);
		while (this.GetComponent<Show_Image>().Completed == false)
			yield return null;

		base.OnDistroyChangePosition();
	}
}
