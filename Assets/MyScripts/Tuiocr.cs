using System;
using System.Collections;
using System.Collections.Generic;
using TouchScript.Gestures;
using TouchScript.Gestures.TransformGestures;
using TouchScript.Hit;
using UnityEngine;

public class Tuiocr : MonoBehaviour
{
#if UNITY_EDITOR
	private void Reset() //挂载时触发
	{
		// 自动添加需要的脚本组件
		if (GetComponent<TapGesture>() == null)
		{
			gameObject.AddComponent<TapGesture>();
		}
		if (GetComponent<PressGesture>() == null)
		{
			gameObject.AddComponent<PressGesture>();
		}
		if (GetComponent<BoxCollider2D>() == null)
		{
			gameObject.AddComponent<BoxCollider2D>();
		}
	}
#endif

	private Vector3 Offset;
	private float zCoordinate;
	private void OnEnable()
	{
		//if (kind == Kind.Tap)
		//{
		//	GetComponent<TapGesture>().Tapped += endHandler;
		//	GetComponent<PressGesture>().Pressed += pressedHandler;
		//	GetComponent<TapGesture>().Cancelled += endHandler;
		//	GetComponent<PressGesture>().Cancelled += endHandler;
		//}
		//if (kind == Kind.Drag)
		//{
		//	GetComponent<TapGesture>().Tapped += endHandler;
		//	GetComponent<TransformGesture>().Transformed += OnTransformed;
		//	GetComponent<TransformGesture>().TransformCompleted += endHandler;
		//	GetComponent<PressGesture>().Pressed += pressedHandler;
		//	GetComponent<TapGesture>().Cancelled += endHandler;
		//	GetComponent<PressGesture>().Cancelled += endHandler;
		//	GetComponent<TransformGesture>().Cancelled += endHandler;

		//	zCoordinate = Camera.main.WorldToScreenPoint(transform.position).z;
		//}
	}
	private void OnDisable()
	{
		//if (kind == Kind.Tap)
		//{
		//	GetComponent<TapGesture>().Tapped -= endHandler;
		//	GetComponent<PressGesture>().Pressed -= pressedHandler;
		//	GetComponent<TapGesture>().Cancelled -= endHandler;
		//	GetComponent<PressGesture>().Cancelled -= endHandler;
		//}
		//if (kind == Kind.Drag)
		//{
		//	GetComponent<TapGesture>().Tapped -= endHandler;
		//	GetComponent<TransformGesture>().Transformed -= OnTransformed;
		//	GetComponent<TransformGesture>().TransformCompleted -= endHandler;
		//	GetComponent<PressGesture>().Pressed -= pressedHandler;
		//	GetComponent<TapGesture>().Cancelled -= endHandler;
		//	GetComponent<PressGesture>().Cancelled -= endHandler;
		//	GetComponent<TransformGesture>().Cancelled -= endHandler;

		//	zCoordinate = Camera.main.WorldToScreenPoint(transform.position).z;
		//}
	}
	public Kind kind=Kind.Tap;
	public enum Kind
	{
		Tap=0,Drag=1
	}
	//private void endHandler(object sender, EventArgs e) // 手抬起后
	//{
	//	Debug.Log("END!");
	//	if (kind == Kind.Tap)
	//	{
	//		var B = GetComponent<Trigger_Multy_Button_Base>();
	//		B.Distroy = true;
	//	}
	//}
	//private void pressedHandler(object sender, EventArgs e)
	//{
	//	Debug.Log("PRESS!");
	//	if (kind == Kind.Tap)
	//	{
	//		var B = GetComponent<Trigger_Multy_Button_Base>();
	//		B.ButtonDownAtFirst();
	//	}
	//	if (kind == Kind.Drag)
	//	{
	//		var transformGesture = GetComponent<TransformGesture>();
	//		Vector3 screenPosition = new Vector3(
	//			transformGesture.ScreenPosition.x,
	//			transformGesture.ScreenPosition.y,
	//			zCoordinate);
	//		Offset = transform.position - Camera.main.ScreenToWorldPoint(screenPosition) ;
	//	}
	//}


	//private void OnTransformed(object sender, System.EventArgs e)
	//{
	//	Debug.Log("DRAG!");
	//	// 更新物体位置
	//	var transformGesture = GetComponent<TransformGesture>();
	//	Vector3 screenPosition = new Vector3(
	//		transformGesture.ScreenPosition.x,
	//		transformGesture.ScreenPosition.y,
	//		zCoordinate);

	//	transform.position = Camera.main.ScreenToWorldPoint(screenPosition) + Offset;
	//}

	private bool lastHit;
	public bool Hit;

	void LateUpdate()
    {
        if(Hit&&lastHit==false)
		{
			Debug.Log("PRESS!");
			if (kind == Kind.Tap)
			{
				var B = GetComponent<Trigger_Multy_Button_Base>();
				B.ButtonDownAtFirst();
			}
		}
		else if(lastHit&&Hit==false)
		{
			Debug.Log("END!");
			if (kind == Kind.Tap)
			{
				var B = GetComponent<Trigger_Multy_Button_Base>();
				B.Distroy = true;
			}
		}
		lastHit = Hit;
		Hit = false;
    }
}
