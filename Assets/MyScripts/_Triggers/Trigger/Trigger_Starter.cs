using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Trigger_Starter : Trigger
{
	[SerializeField]
	private Trigger_Starter Next_Starter;
	[SerializeField]
	private Trigger_Button_Base[] First_Buttons;
	protected override void OnClick()
	{
		foreach (Trigger_Button_Base t in First_Buttons)
		{
			if(t!=null)
				t.Click = true;
		}
	}
	protected override void OnDistroy()
	{
		Debug.Log("Distroy" + this.name);
		if (Next_Starter != null)
			Next_Starter.Click = true;
	}
#if UNITY_EDITOR
	protected float textOffsetY = 0.5f; // 文字在 Y 轴的偏移量
	protected void OnDrawGizmos()
	{
		Vector3 startPos, endPos, lineMidPoint, textPosition;
		if (Main_Controller.ShowRelationshipLine && Next_Starter != null)
		{
			Gizmos.color = Color.grey;
			startPos = this.transform.position;
			endPos = (this.transform.position + 8f * Next_Starter.transform.position) / 9f;

			Gizmos.DrawLine(this.transform.position,
				(this.transform.position + 8f * Next_Starter.transform.position) / 9f);
			Gizmos.DrawWireSphere((this.transform.position + 8f * Next_Starter.transform.position) / 9f,
				0.2f);


			lineMidPoint = (startPos + endPos) / 2; // 线条中点
			textPosition = lineMidPoint + new Vector3(0, textOffsetY, 0); // 向上偏移

			//绘制文字
			Handles.Label(
				textPosition,
				"触发下一幕",  // 要显示的文字内容
				Trigger_Button_Base.CreateTextStyle(Color.grey) // 文字样式
			);
		}
		if (Main_Controller.ShowRelationshipLine && First_Buttons != null && First_Buttons.Length != 0)
		{
			foreach (Trigger_Button_Base t in First_Buttons)
			{
				Gizmos.color = Color.green;
				if (t == null) continue;

				startPos = this.transform.position;
				endPos = (this.transform.position + 8f * t.transform.position) / 9f;

				Gizmos.DrawLine(this.transform.position,
					(this.transform.position + 8f * t.transform.position) / 9f);
				Gizmos.DrawWireSphere((this.transform.position + 8f * t.transform.position) / 9f,
					0.1f);


				lineMidPoint = (startPos + endPos) / 2; // 线条中点
				textPosition = lineMidPoint + new Vector3(0, textOffsetY, 0); // 向上偏移

				//绘制文字
				Handles.Label(
					textPosition,
					"幕开场触发",  // 要显示的文字内容
					Trigger_Button_Base.CreateTextStyle(Color.green) // 文字样式
				);
			}
		}
	}
#endif
}
