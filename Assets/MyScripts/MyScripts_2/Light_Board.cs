using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Light_Board : Trigger_Board
{
	protected override void OnClick()
	{
		this.gameObject.SetActive(false);
	}
	protected override void OnDistroy()
	{
		this.gameObject.SetActive(false);
	}
}
