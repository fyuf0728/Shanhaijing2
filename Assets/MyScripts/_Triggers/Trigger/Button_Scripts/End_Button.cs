using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class End_Button : Trigger_Button_Base
{
	[SerializeField]
	private Trigger_Starter End_Starter;
	public Mid_Cards_Control m;
	protected override void OnClick()
	{
		if (m != null) m.Close();
		if (Restart_Game) StartCoroutine("Restart");
		else End_Starter.Distroy = true;
	}
	public bool Restart_Game=false;
#if UNITY_EDITOR
	protected override void OnDrawGizmos()
	{
		Vector3 startPos, endPos, lineMidPoint, textPosition;
		if (Main_Controller.ShowRelationshipLine && End_Starter != null)
		{
			Gizmos.color = Color.blue;
			if (Vector3.Equals(this.transform.position, End_Starter.transform.position))
			{
				startPos = endPos = this.transform.position;
				textOffsetY = 3f;
				Gizmos.DrawWireSphere(this.transform.position,
					1f);
			}
			else
			{
				startPos = endPos = this.transform.position;
				//startPos = this.transform.position;
				//endPos = (this.transform.position + 8f * End_Starter.transform.position) / 9f;
				textOffsetY = 0.5f;

				Gizmos.DrawLine(this.transform.position,
					(this.transform.position + 8f * End_Starter.transform.position) / 9f);
				Gizmos.DrawWireSphere((this.transform.position + 8f * End_Starter.transform.position) / 9f,
					0.2f);
			}
			lineMidPoint = (startPos + endPos) / 2; // 线条中点
			textPosition = lineMidPoint + new Vector3(0, textOffsetY, 0); // 向上偏移

			//绘制文字
			Handles.Label(
				textPosition,
				"结束幕",  // 要显示的文字内容
				CreateTextStyle(Color.blue) // 文字样式
			);
		}
	}
#endif
	IEnumerator Restart()
	{
		yield return new WaitForSeconds(1.6f);
		int sceneIndex = SceneManager.GetActiveScene().buildIndex;
		SceneManager.LoadScene(sceneIndex);
	}
}
