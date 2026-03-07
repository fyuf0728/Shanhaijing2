using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class Edit_Mode : MonoBehaviour
{
#if UNITY_EDITOR

	/* 
	 * 这里的代码负责“编辑模式”与“游戏模式”
	 * 在编辑器中，堆叠太多东西不好，所以编辑模式里，物体可以随便拖动位置，此时位置的改变没有任何影响。
	 * 在游戏模式下，物体就会回到它们在游戏中将会出现的位置，此时改变它们的位置就会改变它们将来在游戏中出现的位置
	 * 
	 * 这个功能有时候需要手动保存，注意。

	*/


	public static bool EDIT_MODE=false;

	static bool SceneHideButtonFlag = false;
	static bool SceneFlag = false;
	static bool[] SceneHideFlag = new bool[50];
	static GameObject[] SceneObject = new GameObject[50];
	static bool PlayModeSaveFlag = false, EditModeSaveFlag = false;
	static List<string> SceneName = new List<string> // 文件夹名称，相关功能已关闭
	{
		"S0",
		"S5",
		"S6",
		"S7",
		"S8",
		"S9",
		//"S14",
		//"S23",
		//"S56",
		//"Congratulations",
		//"Usage",
		"LOCKS",
		"Lock4",
		"Mid_Cards",
		"Lights",
	};
	[InitializeOnLoadMethod]
	static void InitializeOnLoadMethod()
	{
		if (SceneFlag == false) // 初始化一切
		{
			GotoSavePos();
			SceneFlag = true;
			for (int i = 0; i < SceneName.Count; i++) // 用来初始化这个小数组
			{
				bool a = false;
				if (GameObject.Find(SceneName[i]) == null)
				{
					continue;
				}
				if (GameObject.Find(SceneName[i]) != null)
				{
					SceneObject[i] = GameObject.Find(SceneName[i]);
					GameObject A = SceneObject[i];
					foreach (Transform child in A.transform)
					{
						if (child.gameObject.activeSelf)
						{
							SceneHideFlag[i] = false;
							a = true;
							break;
						}
					}
					if(a==false)
					{
						SceneHideFlag[i] = true;
					}
				}
			}
		}
		SceneView.onSceneGUIDelegate = delegate (SceneView sceneView)
		{
			Handles.BeginGUI();
			if(GUI.Button(new Rect(20f, 20f, 100f, 35f)," "))
			{
				EDIT_MODE = !EDIT_MODE;
				if (EDIT_MODE)
				{
					Debug.Log("已进入线索视图");
					EnterEditMode();
				}
				else if (!EDIT_MODE)
				{
					Debug.Log("已退出线索视图");
					ExitEditMode();
				}
			}

			if (EDIT_MODE == false)
			{
				GUI.Label(new Rect(30f, 20f, 80f, 35f), "进入线索视图");
				GUI.Label(new Rect(125f, 12f, 180f, 55f), "【游玩视图】 Play Mode");
				if (PlayModeSaveFlag)
				{
					GUI.Label(new Rect(20f, 40f, 380f, 55f), "离开线索视图，物件游玩位置将自动保存（直接开始游戏除外）");
					if (GUI.Button(new Rect(350f, 20f, 100f, 35f), "保存游玩视图"))
					{
						SavePlayMode();
					}
				}
				else
				{
					GUI.Label(new Rect(20f, 40f, 380f, 55f), "刚刚脱离编辑器运行，此视图物件位置不会保存");
					if (GUI.Button(new Rect(350f, 20f, 100f, 35f), "保存游玩视图"))
					{
						SavePlayMode();
					}
					if (GUI.Button(new Rect(350f, 60f, 100f, 35f), "保存线索视图"))
					{
						SaveEditMode();
					}
				}
			}
			if (EDIT_MODE == true)
			{
				GUI.Label(new Rect(30f, 20f, 80f, 35f), "进入游玩视图");
				GUI.Label(new Rect(125f, 12f, 180f, 55f), "【线索视图】 Edit Mode");
				if (EditModeSaveFlag)
				{
					GUI.Label(new Rect(20f, 40f, 380f, 55f), "离开线索视图，物件线索位置将自动保存（直接开始游戏除外）");
					if (GUI.Button(new Rect(350f, 20f, 100f, 35f), "保存线索视图"))
					{
						SaveEditMode();
					}
				}
				else
				{
					GUI.Label(new Rect(20f, 40f, 380f, 55f), "刚刚脱离编辑器运行，此视图物件位置不会自动保存");
					if (GUI.Button(new Rect(350f, 20f, 100f, 35f), "保存游玩视图"))
					{
						SavePlayMode();
					}
					if (GUI.Button(new Rect(350f, 60f, 100f, 35f), "保存线索视图"))
					{
						SaveEditMode();
					}
				}
			}

			/*
			 
			这里的代码想实现将场景物体便捷地隐藏的功能，但是代码将它们隐藏后没法再取消隐藏，最好是整一个存档存在项目里……总之做出来比较麻烦，目前还有问题


			if (GUI.Button(new Rect(20f, 95f, 130f, 27f), "层级视图栏开关"))
			{
				SceneHideButtonFlag = !SceneHideButtonFlag;
				if (SceneHideButtonFlag) SceneFlag = false;
			}
			else if (SceneHideButtonFlag) //层级视图栏
			{

				float ButtonX = 20f, ButtonY = 135f; int ButtonNum = 0;
				for (int i = 0; i < SceneName.Count; i++) // 用来巧妙控制各个场景的开启和关闭
				{
					if ((SceneObject[i]!=null&& SceneObject[i].activeSelf==false) ||GameObject.Find(SceneName[i]) == null)
					{
						continue;
					}
					Rect nowRect = new Rect(ButtonX, ButtonY, 110f, 20f);
					if (GUI.Button(nowRect, SceneName[i]))
					{
						if (EDIT_MODE && SceneHideFlag[i] == false) //关闭时候保存
						{
							SetEditPos();
						}
						if (!EDIT_MODE && SceneHideFlag[i] == false) //关闭时候保存
						{
							SetSavePos();
						}
						if (EDIT_MODE && SceneHideFlag[i] == true) //开启时候保存
						{
							SetEditPos();
						}
						if (!EDIT_MODE && SceneHideFlag[i] == true) //开启时候保存
						{
							SetSavePos();
						}

						if (SceneObject[i] != null || GameObject.Find(SceneName[i]) != null)
						{
							GameObject A;
							if (SceneObject[i] != null) A = SceneObject[i];
							else
							{
								A = GameObject.Find(SceneName[i]);
								SceneObject[i] = A;
							}
							foreach (Transform child in A.transform)
							{
								child.gameObject.SetActive(SceneHideFlag[i]);
							}
						}

						if (EDIT_MODE && SceneHideFlag[i] == true) //开启时候打开
						{
							GotoEditPos();
						}
						if (!EDIT_MODE && SceneHideFlag[i] == true) //开启时候打开
						{
							GotoSavePos();
						}

						SceneHideFlag[i] = !SceneHideFlag[i];
					}

					if (!SceneHideFlag[i])
					{
						GUI.Label(new Rect(ButtonX + 115f, ButtonY, 50f, 20f), "已开启！");
					}
					else
					{
						GUI.Label(new Rect(ButtonX + 115f, ButtonY, 50f, 20f), "关闭");
					}

					ButtonY += 23f; ButtonNum++;
					if (ButtonNum % 15 == 14)
					{
						ButtonX += 170f; ButtonY = 135f;
					}
				}
			}

			*/


			Handles.EndGUI();

		};
	}
	public static void SetEditPos()
	{
		GameObject[] allActiveObjects = Object.FindObjectsOfType<GameObject>();
		foreach (GameObject obj in allActiveObjects)
		{
			if (obj.GetComponent<Trigger_Board>() != null)
			{
				obj.GetComponent<Trigger_Board>().Set_Edit_Pos();
			}
		}
	}
	public static void SetSavePos()
	{
		GameObject[] allActiveObjects = Object.FindObjectsOfType<GameObject>();
		foreach (GameObject obj in allActiveObjects)
		{
			if (obj.GetComponent<Trigger_Board>() != null)
			{
				obj.GetComponent<Trigger_Board>().Set_Saved_Pos();
			}
		}
	}
	public static void GotoEditPos()
	{
		GameObject[] allActiveObjects = Object.FindObjectsOfType<GameObject>();
		foreach (GameObject obj in allActiveObjects)
		{
			if (obj.GetComponent<Trigger_Board>() != null)
			{
				obj.GetComponent<Trigger_Board>().Return_ToEditModePos();
			}
		}
	}
	public static void GotoSavePos()
	{
		GameObject[] allActiveObjects = Object.FindObjectsOfType<GameObject>();
		foreach (GameObject obj in allActiveObjects)
		{
			if (obj.GetComponent<Trigger_Board>() != null)
			{
				obj.GetComponent<Trigger_Board>().Return_ToPlayModePos();
			}
		}
	}
	static void SaveEditMode()
	{
		//将所有edit保存并退出
		GameObject[] allActiveObjects = Object.FindObjectsOfType<GameObject>();

		foreach (GameObject obj in allActiveObjects)
		{
			if (obj.GetComponent<Trigger_Board>() != null)
			{
				obj.GetComponent<Trigger_Board>().Set_Edit_Pos();
			}
		}
		//EditModeSaveFlag = true;
	}
	static void SavePlayMode()
	{
		//将所有edit保存并退出
		GameObject[] allActiveObjects = Object.FindObjectsOfType<GameObject>();

		foreach (GameObject obj in allActiveObjects)
		{
			if (obj.GetComponent<Trigger_Board>() != null)
			{
				obj.GetComponent<Trigger_Board>().Set_Saved_Pos();
			}
		}
		PlayModeSaveFlag = true;
	}
	static void ExitEditMode()
	{
		Main_Controller.ShowRelationshipLine = false;

		//将所有edit保存并退出
		GameObject[] allActiveObjects = Object.FindObjectsOfType<GameObject>();

		if (!EditModeSaveFlag)
		{
			EditModeSaveFlag = true;
		}
		else
			foreach (GameObject obj in allActiveObjects)
			{
				if (obj.GetComponent<Trigger_Board>() != null)
				{
					obj.GetComponent<Trigger_Board>().Set_Edit_Pos();
				}
			}
		foreach (GameObject obj in allActiveObjects)
		{
			if (obj.GetComponent<Trigger_Board>() != null)
			{
				obj.GetComponent<Trigger_Board>().Return_ToPlayModePos(); //这里两步一定要分开进行，否则子物体会乱飘！
			}
		}
	}
	static void EnterEditMode()
	{
		Main_Controller.ShowRelationshipLine = true;

		//将所有play mode pos保存并退出
		GameObject[] allActiveObjects = Object.FindObjectsOfType<GameObject>();
		if(!PlayModeSaveFlag)
		{
			PlayModeSaveFlag = true;
		}
		else
			foreach (GameObject obj in allActiveObjects)
			{
				if (obj.GetComponent<Trigger_Board>() != null)
				{
					obj.GetComponent<Trigger_Board>().Set_Saved_Pos();
				}
			}
		foreach (GameObject obj in allActiveObjects)
		{
			if (obj.GetComponent<Trigger_Board>() != null)
			{
				obj.GetComponent<Trigger_Board>().Return_ToEditModePos(); //这里两步一定要分开进行，否则子物体会乱飘！
			}
		}
	}




	//public Mesh mesh; // 要绘制的网格

	//void OnDrawGizmos()
	//{
	//	Gizmos.color = Color.yellow;
	//	Gizmos.DrawWireMesh(mesh, this.transform.position, this.transform.rotation,this.transform.localScale);
	//}
#endif
}