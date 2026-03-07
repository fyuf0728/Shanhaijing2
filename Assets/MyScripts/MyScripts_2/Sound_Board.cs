using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sound_Board : Trigger_Board
{
	[Header("播报的提示：")]
	public AudioClip audioClip;
	protected override void OnClick()
	{
		base.OnClick();
		if(audioClip!=null)
		{
			//Debug.Log("音乐！");

			Main_Controller.AudioTips.clip = audioClip;
			Main_Controller.AudioTips.Play();
		}
	}
	protected override void OnDistroy()
	{
		base.OnDistroy();
	}
#if UNITY_EDITOR
	public override string SetBoardGizmosText()
	{
		if (audioClip != null)
			return "播报提示：" + audioClip.name;
		else return "未指定提示语";
	}
	public Mesh mesh; // 要绘制的网格
	void OnDrawGizmos()
	{
		Gizmos.color = Color.white;
		Gizmos.DrawMesh(mesh, this.transform.position, this.transform.rotation, this.transform.localScale);
	}
#endif
}