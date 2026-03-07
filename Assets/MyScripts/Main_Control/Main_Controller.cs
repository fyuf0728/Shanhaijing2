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
	public static int ScreenX = 1285;
	public static int ScreenY = 628;
	public static Audio_Manager AudioManager;
	public static AudioSource AudioTips;
	[Header("按钮_____打开线索显示线")]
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
		AudioManager = GameObject.Find("Audio_Source").GetComponent<Audio_Manager>();
		AudioTips = GameObject.Find("Audio_Tips").GetComponent<AudioSource>();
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
