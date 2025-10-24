using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Moving_Board : Trigger_Board
{
	Vector3 AimPosition, OriPosition;
	Vector3 AimScale, OriScale;
	public bool HasClicked;
	public bool DISABLE;
	protected override void Start()
	{
		base.Start();
		AimScale = this.transform.localScale;
		AimPosition = SavedPosition;
		OriPosition = AimPosition + new Vector3(0, -22f, 0);
		OriScale = new Vector3(AimScale.x * 0.1f, AimScale.y * 0.3f, AimScale.z + 0.3f); //缩小到下方
	}

	Coroutine MoveForward,MoveBack;
	private bool forwardFlag, backwardFlag;
	protected override void OnClick()
	{
		if (DISABLE) return;
		HasClicked = true;

        if (backwardFlag == true) // 为 forward 做准备
		{
			StopCoroutine(MoveBack);
			MoveBack = null;
			backwardFlag = false;
		}
		if (MoveForward == null)
			MoveForward = StartCoroutine(Move("Forward"));
	}
	protected override void OnDistroy()// 为 backward 做准备
	{
		if (forwardFlag == true)
		{
			StopCoroutine(MoveForward);
			MoveForward = null;
			forwardFlag = false;
		}
		if (MoveBack == null)
			MoveBack = StartCoroutine(Move("Backward"));
	}

// ------------------ 移动 ----------------- //

	private float nowState = 0;
	private float VelocityRate = 0.05f;
	IEnumerator Move(string aim)
	{
		float nowAim = 0;
		bool showflag = false;
		if (aim == "Forward")
		{
			forwardFlag = true;
			nowAim = 1;
		}
		else if (aim == "Backward")
		{
			backwardFlag = true;
			nowAim = 0;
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
			transform.localScale = OriScale + nowState * (AimScale - OriScale);

			if (aim == "Forward" && showflag == false)// && Mathf.Abs(nowState - 0.2f) <= 0.1f)
			{
				this.GetComponent<Show_Image>().OnFromInvisible = true;
				showflag = true;
			}
			if (aim == "Backward" && showflag == false)// && Mathf.Abs(nowState - 0.5f) <= 0.1f)
			{
				this.GetComponent<Show_Image>().OffFromVisible = true;
				showflag = true;
			}


			yield return null;
		}
		if (aim == "Forward")
		{
			forwardFlag = false;
			MoveForward = null;
			EndForwardBehavior();
		}
		if (aim == "Backward")
		{
			backwardFlag = false;
			MoveBack = null;
			EndBackwardBehavior();
			base.OnDistroy();
		}
	}
	protected virtual void EndForwardBehavior()
	{

	}
	protected virtual void EndBackwardBehavior()
	{

	}
}
