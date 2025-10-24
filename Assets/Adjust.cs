using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Windows;
using static UnityEngine.Rendering.DebugUI;

public class Adjust : MonoBehaviour
{
	public Vector3 canvasOriPos;
	public GameObject rawImage;
	private void Start()
	{
		canvasOriPos = rawImage.transform.position;
	}
	float x=0f, y=0f;
	public void AdjustX(string a)
	{
		float X = 0f;
		if (float.TryParse(a, out X))
		{
			x = X;
		}
		else
		{
			x = 0;
		}
		rawImage.transform.position = canvasOriPos + Vector3.right * x + Vector3.up * y;
	}
	public void AdjustY(string a)
	{
		float X = 0f;
		if (float.TryParse(a, out X))
		{
			y = X;
		}
		else
		{
			y = 0;
		}
		rawImage.transform.position = canvasOriPos + Vector3.right * x + Vector3.up * y;
	}
	public void SetLock(bool b)
	{
		Main_Controller.LockIsWin = b;
	}
	public void SetMouse(bool b)
	{
		Main_Controller.MouseInput = b;
	}
	public GameObject ved;
	public void SetVedio(bool b)
	{
		ved.SetActive(b);
	}
}
