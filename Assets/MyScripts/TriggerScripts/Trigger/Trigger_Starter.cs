using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trigger_Starter : Trigger
{
	[SerializeField]
	private Trigger_Starter Next_Starter;
	[SerializeField]
	private Trigger_Multy_Button_Base[] First_Buttons;
	protected override void OnClick()
	{
		foreach (Trigger_Multy_Button_Base t in First_Buttons)
		{
			t.Click = true;
		}
	}
	protected override void OnDistroy()
	{
		Debug.Log("Distroy" + this.name);
		if (Next_Starter != null)
			Next_Starter.Click = true;
	}
	protected void OnDrawGizmos()
	{
		if (Main_Controller.ShowRelationshipLine && Next_Starter != null)
		{
			Gizmos.color = Color.grey;
			Gizmos.DrawLine(this.transform.position,
				(this.transform.position + 8f * Next_Starter.transform.position) / 9f);
			Gizmos.DrawWireSphere((this.transform.position + 8f * Next_Starter.transform.position) / 9f,
				0.2f);
		}
		if (Main_Controller.ShowRelationshipLine && First_Buttons != null && First_Buttons.Length != 0)
		{
			foreach (Trigger_Multy_Button_Base t in First_Buttons)
			{
				Gizmos.color = Color.green;

				if (t == null) continue;

				Gizmos.DrawLine(this.transform.position,
					(this.transform.position + 8f * t.transform.position) / 9f);
				Gizmos.DrawWireSphere((this.transform.position + 8f * t.transform.position) / 9f,
					0.1f);
			}
		}
	}
}
