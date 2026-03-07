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
	//public GameObject boarderH;
	//public GameObject boarderV;
	//public GameObject bu, bl, bd, br, bTh, bTl, bTr;
	//public static float Bu, Bl, Bd, Br, BTh, BTl, BTr, BmidH, BmidV;
	//private void Awake()
	//{
	//	Bu = bu.transform.position.y;
	//	Bd = bd.transform.position.y;
	//	BTh = bTh.transform.position.y;
	//	Bl = bl.transform.position.x;
	//	Br = br.transform.position.x;
	//	BTl = bTl.transform.position.x;
	//	BTr = bTr.transform.position.x;
	//	BmidH = boarderH.transform.position.y;
	//	BmidV = boarderV.transform.position.x;
	//}
	private void Start()
	{
		canvasOriPos = rawImage.transform.position;
	}
	//float x=0f, y=0f;
	//public void AdjustX(string a)
	//{
	//	float X = 0f;
	//	if (float.TryParse(a, out X))
	//	{
	//		x = X;
	//	}
	//	else
	//	{
	//		x = 0;
	//	}
	//	boarderV.transform.position = canvasOriPos + Vector3.right * x;// + Vector3.up * y;
	//	BmidV = boarderV.transform.position.x;

	//}
	//public void AdjustY(string a)
	//{
	//	float X = 0f;
	//	if (float.TryParse(a, out X))
	//	{
	//		y = X;
	//	}
	//	else
	//	{
	//		y = 0;
	//	}
	//	//rawImage.transform.position = canvasOriPos + Vector3.up * y;// + Vector3.right * x
	//	boarderH.transform.position = canvasOriPos + Vector3.up * y;
	//	BmidH = boarderH.transform.position.y;
	//}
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
