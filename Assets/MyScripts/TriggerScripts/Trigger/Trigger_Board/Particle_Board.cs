using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Particle_Board : Moving_Board
{
    [SerializeField]
    private ParticleSystem MyParticle;
    [SerializeField]
    private ParticleSystem MyParticle2;
    [SerializeField]
	private float Delaytime = 0;

	protected override void EndForwardBehavior()
	{
		StartCoroutine(Timer(Delaytime));
	}
	IEnumerator Timer(float delaytime)
	{
		yield return new WaitForSeconds(delaytime);
		MyParticle.Play();
		if(MyParticle2!=null)
            MyParticle2.Play();
    }
	private void OnDrawGizmos()
	{
		if (Main_Controller.ShowRelationshipLine && MyParticle != null)
		{
			Gizmos.color = Color.cyan;
			if (Vector3.Equals(this.transform.position, MyParticle.transform.position))
			{
				Gizmos.DrawWireSphere(this.transform.position,
					2f);
			}
			else
			{
				Gizmos.DrawLine(this.transform.position,
					(this.transform.position + 8f * MyParticle.transform.position) / 9f);
				Gizmos.DrawWireSphere((this.transform.position + 8f * MyParticle.transform.position) / 9f,
					0.2f);
			}
		}
	}
}
