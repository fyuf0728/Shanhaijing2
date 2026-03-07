using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Time_Button : Board_Button
{
	[SerializeField]
	private float delay_time = 1f;

	protected override void OnClick() // 用来触发Board升起的Button，当点击时结束并触发下一个Button  注意：按钮的Click是OnDistroy!!!!
	{
		base.OnClick();

		if(delay_time<=0f)
		{
			this.Distroy = true;
			this.StartLifeTime = -100f; // 取消掉新手保护期
		}

		else
			StartCoroutine(Timer(delay_time));
	}
	IEnumerator Timer(float time)
	{
		yield return new WaitForSeconds(time);
		this.StartLifeTime = -100f; // 取消掉新手保护期
		this.Distroy = true;
	}
	protected override void SetGizmosKind()
	{
		displayText = "延时按钮 "+ delay_time.ToString()+"秒";
		ButtonLineColor = new Color(1.0f, 0.3f, 0.0f); //橙色
	}
}
