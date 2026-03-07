using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Smoke_Board : Trigger_Board
{
    public GameObject MyParticle;
	protected override void OnClick()
	{
		base.OnClick();
		MyParticle.SetActive(true);
	}
	protected override void OnDistroy()
	{
		base.OnDistroy();
		MyParticle.SetActive(false);
	}
}
