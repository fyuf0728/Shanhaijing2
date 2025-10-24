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
		StartCoroutine(Timer(delay_time));
	}
	IEnumerator Timer(float time)
	{
		yield return new WaitForSeconds(time);
		this.Distroy = true;
	}
	protected override void SetGizmosColor()
	{
		Gizmos.color = new Color(1.0f, 0.3f, 0.0f); //橙色
	}
}
