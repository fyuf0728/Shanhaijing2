using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Main_Controller : MonoBehaviour
{
	public static bool ShowRelationshipLine = false;
	public static bool MouseInput = false;
	public static bool LockIsWin = false;
	public bool lockIsWin = false;
	public bool mouseInput = false;
	public static Vector3 ScreenLeft, ScreenRight, ScreenMid;
	public static int ScreenX = 1285;
	public static int ScreenY = 628;
	public GameObject cube0, cube1, cube2;
	[SerializeField]
	private bool _showRelationshipLine;
#if UNITY_EDITOR
	private void OnValidate()
	{
		ShowRelationshipLine = _showRelationshipLine;
	}
#endif
    private void Start()
	{
		ScreenLeft = cube0.transform.position;
		ScreenRight = cube1.transform.position;
		ScreenMid = cube2.transform.position;
		Application.targetFrameRate = 60;
    }
    private void Update()
	{
		lockIsWin = LockIsWin;
		mouseInput = MouseInput;
		if (Input.GetKeyDown(KeyCode.Escape))
			Application.Quit();
	}
}
