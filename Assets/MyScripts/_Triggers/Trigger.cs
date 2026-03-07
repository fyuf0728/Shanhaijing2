using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Trigger : MonoBehaviour
{
	public bool Click, Distroy;
	protected virtual void Update()
	{
		if (Click)
		{
			//Debug.Log($"{transform.parent.name}-{name} => Click! - {this.GetType()}");
			Click = false;
			OnClick();
		}
		if (Distroy)
		{
			//Debug.Log($"{transform.parent.name}-{name} => Distroy! - {this.GetType()}");
			Distroy = false;
			OnDistroy();
		}
	}
	protected abstract void OnClick();
	protected abstract void OnDistroy();
}
