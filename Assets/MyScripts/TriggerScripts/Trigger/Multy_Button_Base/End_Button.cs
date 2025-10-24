using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class End_Button : Trigger_Multy_Button_Base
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
	protected override void OnDrawGizmos()
	{
		if (Main_Controller.ShowRelationshipLine && End_Starter != null)
		{
			Gizmos.color = Color.blue;
			if (Vector3.Equals(this.transform.position, End_Starter.transform.position))
			{
				Gizmos.DrawWireSphere(this.transform.position,
					1f);
			}
			else
			{
				Gizmos.DrawLine(this.transform.position,
					(this.transform.position + 8f * End_Starter.transform.position) / 9f);
				Gizmos.DrawWireSphere((this.transform.position + 8f * End_Starter.transform.position) / 9f,
					0.2f);
			}
		}
	}
	IEnumerator Restart()
	{
		yield return new WaitForSeconds(1.6f);
		int sceneIndex = SceneManager.GetActiveScene().buildIndex;
		SceneManager.LoadScene(sceneIndex);
	}
}
