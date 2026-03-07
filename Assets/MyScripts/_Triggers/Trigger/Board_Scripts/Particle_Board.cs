using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Particle_Board : Moving_Board
{
    [SerializeField]
    private ParticleSystem MyParticle;
    [SerializeField]
    private ParticleSystem MyParticle2;
    [SerializeField]
	private float Delaytime = 0;
	public bool isAudio_CollectCard;

	protected override void EndForwardBehavior()
	{
		StartCoroutine(Timer(Delaytime));
	}
	IEnumerator Timer(float delaytime)
	{
		if (isAudio_CollectCard) Main_Controller.AudioManager.PlaySoundCard();

		yield return new WaitForSeconds(delaytime);

		if (MyParticle != null)
			MyParticle.Play();
		if(MyParticle2 != null)
            MyParticle2.Play();
	}
#if UNITY_EDITOR
	protected float textOffsetY = 0.5f; // 文字在 Y 轴的偏移量
	private void OnDrawGizmos()
	{
		Vector3 startPos, endPos, lineMidPoint, textPosition;
		if (Main_Controller.ShowRelationshipLine && MyParticle != null)
		{
			Gizmos.color = Color.cyan;
			if (Vector3.Equals(this.transform.position, MyParticle.transform.position))
			{
				startPos = endPos = this.transform.position;
				textOffsetY = 3f;
				Gizmos.DrawWireSphere(this.transform.position,
					2f);
			}
			else
			{
				startPos = this.transform.position;
				endPos = (this.transform.position + 8f * MyParticle.transform.position) / 9f;
				Gizmos.color = Color.cyan;
				textOffsetY = 0.5f;
				//绘制文字
				lineMidPoint = (startPos + endPos) / 2; // 线条中点
				textPosition = lineMidPoint + new Vector3(0, textOffsetY, 0); // 向上偏移
				if (startPos.x > endPos.x && startPos.y < endPos.y) //往上往左
				{
					endPos = this.transform.position;
					Gizmos.color = new Color(Gizmos.color.r, Gizmos.color.g, Gizmos.color.b, 0.3f);
				}
				textPosition = lineMidPoint + new Vector3(0, textOffsetY, 0); // 向上偏移
				Gizmos.DrawLine(this.transform.position,
					(this.transform.position + 8f * MyParticle.transform.position) / 9f);
				Gizmos.DrawWireSphere((this.transform.position + 8f * MyParticle.transform.position) / 9f,
					0.2f);

				Handles.Label(
					textPosition,
					"触发粒子效果",  // 要显示的文字内容
					Trigger_Button_Base.CreateTextStyle(Color.cyan) // 文字样式
				);
			}

		}
	}
#endif

}
