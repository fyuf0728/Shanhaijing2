using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Choose_Card_Lock : Trigger_Button_Base
{
	public bool Choosen = false;
	public bool Debug = false;
	Vector3 oriPos;
	Vector3 oriRot;
	Vector3 oriScl;
	Light2D l;
	float intensityOri,nowintensity;
	public float lightSpeed=4f, SinSpeed=4f,SinRange=1f,OriBallSpeed = 1f, OriBallRange = 2f, BallHeight=5f;
	float startTime=0f;

	Vector3 BallPos;
	float ballAngle, BallRange = 1f, BallSpeed=2f;
	public bool End;
	bool HasEnded;
	void Start()
	{
		oriPos = this.transform.localPosition;
		oriRot = this.transform.eulerAngles;
		oriScl = this.transform.localScale;
		l = this.GetComponent<Light2D>();
		l.intensity *= 0.8f;
		intensityOri = l.intensity;
		nowintensity = intensityOri;
		BallSpeed = OriBallSpeed * 0.7f;
		BallRange = OriBallRange * 0.7f;
	}
	protected override void Update()
	{
		base.Update();

		if(End&&!HasEnded)
		{
			//HasEnded = true;
			//End = false;
			//l.intensity = 0;
			//this.transform.localPosition = oriPos;
			//this.transform.localScale = oriScl * 0.8f;
			//this.transform.eulerAngles = oriRot;
			this.gameObject.SetActive(false);
		}
		if (!HasEnded)
		{
			l.intensity = Mathf.Cos((Time.time - startTime) * lightSpeed) * nowintensity * 0.4f + nowintensity;
			BallPos = this.transform.position + new Vector3(0, 0, -1f) * BallHeight +
											new Vector3(1f, 0, 0) * Mathf.Sin(Time.time * BallSpeed) * BallRange +
											new Vector3(0, 1f, 0) * Mathf.Cos(Time.time * BallSpeed) * BallRange;
			this.transform.LookAt(BallPos);
			if (Choosen)
			{
				this.transform.localPosition = oriPos + Vector3.up * Mathf.Sin((Time.time - startTime) * SinSpeed) * SinRange;
			}
			if (Debug)
			{
				Debug = false;
				ChangeChoose();
			}
		}

	}
	protected override void OnDistroy()
	{
		base.OnDistroy();
		if (!HasEnded)
			ChangeChoose();
	}
	public bool CanCancel = true;
	public void ChangeChoose()
	{
		if (CanCancel) Choosen = !Choosen;
		else Choosen = true;

        if (Choosen)
		{
			BallSpeed = OriBallSpeed;
			BallRange = OriBallRange;
			startTime = Time.time;
			nowintensity = intensityOri * 1.5f;
			this.transform.localScale = oriScl * 1.1f;
		}
		if (!Choosen) //¹Ø±Õ
		{
			BallSpeed = OriBallSpeed*0.7f;
			BallRange = OriBallRange*0.7f;
			this.transform.localPosition = oriPos;
			nowintensity = intensityOri;
			this.transform.localScale = oriScl;
		}
	}
}
