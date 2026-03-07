using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Move_Card : MonoBehaviour
{
	Vector3 oriPos;
	Vector3 oriRot;
	Vector3 oriScl;
	Light2D l;
	float intensityOri, nowintensity;
	public float lightSpeed = 4f, SinSpeed = 4f, SinRange = 1f, OriBallSpeed = 1f, OriBallRange = 2f, BallHeight = 5f;
	public float startTime = 0f;
	public float rotateStartTime = 0f;

	Vector3 BallPos;
	float ballAngle, BallRange = 1f, BallSpeed = 2f;
	public bool DontMove;
	bool nolight;
	void Start()
	{
		oriPos = this.transform.localPosition;
		oriRot = this.transform.eulerAngles;
		oriScl = this.transform.localScale;
		if (this.GetComponent<Light2D>() == null) nolight = true;
		else
		{
			l = this.GetComponent<Light2D>();
			l.intensity *= 0.8f;
			intensityOri = l.intensity;
			nowintensity = intensityOri;
		}
		BallSpeed = OriBallSpeed * 0.7f;
		BallRange = OriBallRange * 0.7f;
	}
	void Update()
	{
		if (!nolight)
			l.intensity = Mathf.Cos((Time.time - startTime) * lightSpeed) * nowintensity * 0.4f + nowintensity;

		BallPos = this.transform.position + new Vector3(0, 0, -1f) * BallHeight +
										new Vector3(1f, 0, 0) * Mathf.Sin((Time.time - rotateStartTime) * BallSpeed) * BallRange +
										new Vector3(0, 1f, 0) * Mathf.Cos((Time.time - rotateStartTime) * BallSpeed) * BallRange;
		this.transform.LookAt(BallPos);
		if (!DontMove)
			this.transform.localPosition = oriPos + Vector3.up * Mathf.Sin((Time.time - startTime) * SinSpeed) * SinRange;
	}
}
