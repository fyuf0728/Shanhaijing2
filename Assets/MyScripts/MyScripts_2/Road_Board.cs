using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Road_Board : Trigger_Board
{
	protected override void OnClick()
	{
		base.OnClick();
		if (this.GetComponent<DirectLine>() != null)
		{
			this.GetComponent<DirectLine>().TurnOn = true;
			this.GetComponent<DirectLine>().TurnOff = false;
		}
	}
	protected override void OnDistroy()
	{
		base.OnDistroy();
		if (this.GetComponent<DirectLine>() != null) this.GetComponent<DirectLine>().TurnOff = true;
		//StartCoroutine(wait());
	}
	protected override void OnDistroyChangePosition()
	{
		// 不进行返回
	}
	//IEnumerator wait()
	//{
	//	yield return new WaitForSeconds(5f);
	//	base.OnDistroyChangePosition();
	//}
	public override string SetBoardGizmosText()
	{
		return "显示路径";
	}
}