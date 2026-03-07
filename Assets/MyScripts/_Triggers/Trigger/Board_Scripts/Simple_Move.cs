using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Simple_Move : MonoBehaviour
{
	public Vector3 AimPosition= Vector3.positiveInfinity, OriPosition= Vector3.positiveInfinity;
	public bool start;
	public bool isMoving;
	void Start()
    {
        
    }

	Coroutine MoveForward;
	void Update()
    {
        if(start)
		{
			if (MoveForward == null && !Equals(AimPosition,Vector3.positiveInfinity)
				&& !Equals(OriPosition, Vector3.positiveInfinity))
			{
				MoveForward = StartCoroutine(Move("Forward"));
				start = false;
			}
		}
	}
	[SerializeField]
	private float VelocityRate = 0.5f;
	IEnumerator Move(string aim)
	{
		isMoving = true;
		float nowAim = 0, nowState = 0;
		if (aim == "Forward")
		{
			nowState = 0;
			nowAim = 1;
		}
		else
		{
			Debug.LogError($"{name}: Move Coroutine Has Wrong Input!");
			yield break;
		}
		while (Mathf.Abs(nowAim - nowState) >= 0.01f)
		{
			nowState = Mathf.Lerp(nowState, nowAim, VelocityRate);
			transform.position = OriPosition + nowState * (AimPosition - OriPosition);

			yield return null;
		}
		if (aim == "Forward")
		{
			MoveForward = null;
			isMoving = false;
			//EndForwardBehavior();
		}
	}
}
