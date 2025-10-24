#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public class DestroyUnValidScript : EditorWindow
{
	private static Transform[] GetChildren(GameObject target)
	{
		if (target == null) return null;

		// 获取所有子物体
		Transform[] allChildren = target.GetComponentsInChildren<Transform>(true);
		return allChildren;
	}
	private static Transform GetFather(GameObject target)
	{
		if (target == null) return null;

		// 获取父物体
		Transform father = target.transform.parent;
		return father;
	}

	[MenuItem("Tools/把所有Show_Image父物体上Show_Image的isFather打开")]
	public static void SetFatherShow_Image()
	{
		GameObject[] allObjects = GameObject.FindObjectsOfType<GameObject>();

		foreach (GameObject obj in allObjects)
		{
			if (obj.GetComponent<Show_Image>() != null)
			{
				// 获取父物体
				Transform Father = GetFather(obj);
				if (Father == null) continue;
				if (Father.GetComponent<Show_Image>() != null && Father.GetComponent<Show_Image>().isFather != true)
				{
					Father.GetComponent<Show_Image>().isFather = true;
					Debug.Log($"让 {obj.name} 的父物体上Show_Image is Father 打开", obj);
				}

			}
		}
	}

	[MenuItem("Tools/把所有非粒子SavePositionBoard换为FadeBoard")]
	public static void SetFadeBoard()
	{
		GameObject[] allObjects = GameObject.FindObjectsOfType<GameObject>();

		foreach (GameObject obj in allObjects)
		{
			if (obj.GetComponent<Save_Position_Board>() != null && obj.GetComponent<ParticleSystem>() == null)
			{
				obj.AddComponent<FadeBoard>();
				Debug.Log($"将 {obj.name} 的SavePositionBoard换为FadeBoard", obj);
			}
		}
	}
	[MenuItem("Tools/为所有挂载有Show_Image物体的图片或文字子物体挂载上Show_Image")]
	public static void SetSonShow_Image()
	{
		GameObject[] allObjects = GameObject.FindObjectsOfType<GameObject>();

		foreach (GameObject obj in allObjects)
		{
			if (obj.GetComponent<Show_Image>() != null && obj.GetComponent<Show_Image>().isFather == true)
			{
				// 获取所有子物体（包括未激活的）
				Transform[] allChildren = GetChildren(obj);
				int attachedCount = 0;

				foreach (Transform child in allChildren)
				{
					// 检查是否已有 Show_Image 组件
					if (child.GetComponent<Show_Image>() == null && (child.GetComponent<SpriteRenderer>() != null || child.GetComponent<TextMesh>() != null))
					{
						// 添加 Show_Image 组件
						child.gameObject.AddComponent<Show_Image>();
						attachedCount++;
					}
				}
				Debug.Log($"让 {obj.name} 的 {attachedCount} 个子物体挂载上Show_Image", obj);

			}
		}
	}
	[MenuItem("Tools/删除所有非图片非文字非isFather物体上的Show_Image")]
	public static void DeleteSonShow_Image()
	{
		GameObject[] allObjects = GameObject.FindObjectsOfType<GameObject>();

		foreach (GameObject obj in allObjects)
		{
			if (obj.GetComponent<Show_Image>() != null && obj.GetComponent<Show_Image>().isFather != true && obj.GetComponent<SpriteRenderer>() == null && obj.GetComponent<TextMesh>() == null)
			{
				Show_Image b = obj.GetComponent<Show_Image>();
				DestroyImmediate(b);
				Debug.Log($"删除 {obj.name} 的 Show_Image", obj);
			}
		}
	}
	[MenuItem("Tools/移动所有Button进第二位")]
	public static void MoveComponentToFirst()
	{
		GameObject[] allObjects = GameObject.FindObjectsOfType<GameObject>();

		foreach (GameObject obj in allObjects)
		{
			Debug.Log($"{obj.name} ", obj);
			if (obj.GetComponent<Trigger_Multy_Button_Base>() != null)
			{
				Debug.Log($"从 {obj.name} 移动Button进第二位", obj);
				Component component = obj.GetComponent<Trigger_Multy_Button_Base>();
				// 将组件移动到第一个位置（仅次于Transform）

				if (component == null) continue;

				Component[] allComponents = component.GetComponents<Component>();
				int currentIndex = System.Array.IndexOf(allComponents, component);

				if (currentIndex <= 1) continue; // 已经在第一或第二位置
												 // 移动到第一个自定义组件位置（索引1）
				for (int i = currentIndex; i > 1; i--)
				{
					UnityEditorInternal.ComponentUtility.MoveComponentUp(component);
				}

			}
		}
	}
	[MenuItem("Tools/选中物体board全部编辑开始，归位现场")]
	public static void Remove1()
	{
		foreach (GameObject obj in Selection.gameObjects)
		{
			if (obj.GetComponent<Trigger_Board>())
			{
				obj.GetComponent<Trigger_Board>().ReturnToPos = true;
				obj.GetComponent<Trigger_Board>().DebugPos();
				Debug.Log($"{obj.name} 归位完成！");
			}
		}

	}
	[MenuItem("Tools/选中物体board全部保存位置")]
	public static void Remove2()
	{
		foreach (GameObject obj in Selection.gameObjects)
		{
			if (obj.GetComponent<Trigger_Board>())
			{
				obj.GetComponent<Trigger_Board>().SavePos = false;
				obj.GetComponent<Trigger_Board>().DebugPos();
			}
		}

		Debug.Log($"存储完成！");
	}
	[MenuItem("Tools/选中物体board全部编辑完成，回到编辑器")]
	public static void Remove3()
	{
		foreach (GameObject obj in Selection.gameObjects)
		{
			if (obj.GetComponent<Trigger_Board>())
			{
				obj.GetComponent<Trigger_Board>().UndoReturn = true;
				obj.GetComponent<Trigger_Board>().DebugPos();
			}
		}

		Debug.Log($"回位完成！");
	}
	[MenuItem("Tools/合规化选中textMesh")]
	public static void textMesh()
	{
		foreach (GameObject obj in Selection.gameObjects)
		{
			if (obj.GetComponent<TextMesh>())
			{
				obj.GetComponent<TextMesh>().anchor = TextAnchor.MiddleCenter;
				obj.GetComponent<TextMesh>().offsetZ = -0.01f;
				obj.transform.localPosition = Vector3.zero;
				if (obj.GetComponent<TextMesh>().text == "确 定\n")
				{
					obj.GetComponent<TextMesh>().text = "确 定";
				}
			}
		}

		Debug.Log($"回位完成！");
	}
	[MenuItem("Tools/合规化选中t-empty")]
	public static void textMes()
	{
		foreach (GameObject obj in Selection.gameObjects)
		{
			if (obj.name == "t-empty")
			{
				obj.transform.localPosition = new Vector3(0, 0, 0.8f);
			}
		}

		Debug.Log($"回位完成！");
	}
	[MenuItem("Tools/合规化选中_Button")]
	public static void textMe()
	{
		foreach (GameObject obj in Selection.gameObjects)
		{
			if (obj.name == "_Button")
			{
				obj.transform.localPosition = new Vector3(0,-3.73f,-0.1f);
			}
		}

		Debug.Log($"回位完成！");
	}

	[MenuItem("Tools/选中选中物体中的所有board")]
	static void SelectAllWithB()
	{
		// 获取场景中所有游戏对象
		List<GameObject> selectedObjects = new List<GameObject>();

		// 筛选名称包含"B"的对象（不区分大小写）
		foreach (GameObject obj in Selection.objects)
		{
			if (obj.GetComponent<Trigger_Board>())
			{
				selectedObjects.Add(obj);
			}
		}

		// 选中这些对象
		Selection.objects = selectedObjects.ToArray();

		Debug.Log($"选中了 {selectedObjects.Count} 个名称包含'B'的对象");
	}
	/*
	 * 
	[MenuItem("Tools/替换选中对象的老旧按钮")]
	public static void RemoveOldButtonsFromSelection()
	{
		int removedCount = 0;

		foreach (GameObject obj in Selection.gameObjects)
		{
			int count = RemoveOldButtonsFromObject(obj);
			removedCount += count;

			if (count > 0)
			{
				Debug.Log($"从 {obj.name} 替换了 {count} 个老旧按钮", obj);
			}
		}

		Debug.Log($"清理完成！共替换了 {removedCount} 个老旧按钮");
	}
	[MenuItem("Tools/替换所有老旧按钮")]
	public static void RemoveAllOldButtons()
	{
		int removedCount = 0;

		// 获取所有游戏对象
		GameObject[] allObjects = GameObject.FindObjectsOfType<GameObject>();

		foreach (GameObject obj in allObjects)
		{
			int count = RemoveOldButtonsFromObject(obj);
			removedCount += count;

			if (count > 0)
			{
				Debug.Log($"从 {obj.name} 替换了 {count} 个老旧按钮", obj);
			}
		}

		Debug.Log($"清理完成！共替换了 {removedCount} 个老旧按钮");
	}

	private static int RemoveOldButtonsFromObject(GameObject obj)
	{
		int removedCount = 0;

		// 找出所有丢失的脚本组件
		if (obj.GetComponent<ThreeInterface_Button>() || obj.GetComponent<TwoInterface_Button>() || obj.GetComponent<Board_Button>())
		{
			removedCount++;
			obj.AddComponent<Trigger_Multy_Button_Base>();
		}

		return removedCount;
	}

	*/

	[MenuItem("Tools/一键清理/移除所有丢失的脚本")]
	public static void RemoveAllMissingScripts()
	{
		int removedCount = 0;

		// 获取所有游戏对象
		GameObject[] allObjects = GameObject.FindObjectsOfType<GameObject>();

		foreach (GameObject obj in allObjects)
		{
			int count = RemoveMissingScriptsFromObject(obj);
			removedCount += count;

			if (count > 0)
			{
				Debug.Log($"从 {obj.name} 移除了 {count} 个丢失脚本", obj);
			}
		}

		Debug.Log($"清理完成！共移除了 {removedCount} 个丢失脚本");
	}

	[MenuItem("Tools/一键清理/移除选中对象的丢失脚本")]
	public static void RemoveMissingScriptsFromSelection()
	{
		int removedCount = 0;

		foreach (GameObject obj in Selection.gameObjects)
		{
			int count = RemoveMissingScriptsFromObject(obj);
			removedCount += count;

			if (count > 0)
			{
				Debug.Log($"从 {obj.name} 移除了 {count} 个丢失脚本", obj);
			}
		}

		Debug.Log($"清理完成！共移除了 {removedCount} 个丢失脚本");
	}

	private static int RemoveMissingScriptsFromObject(GameObject obj)
	{
		int removedCount = 0;

		// 获取所有组件
		Component[] components = obj.GetComponents<Component>();
		List<Component> componentsToRemove = new List<Component>();

		// 找出所有丢失的脚本组件
		foreach (Component component in components)
		{
			if (component == null) // 丢失的脚本显示为 null
			{
				componentsToRemove.Add(component);
			}
		}

		// 移除丢失的脚本
		foreach (Component component in componentsToRemove)
		{
			GameObjectUtility.RemoveMonoBehavioursWithMissingScript(obj);
			removedCount++;
		}

		return removedCount;
	}

	[MenuItem("Tools/一键清理/显示场景中所有丢失脚本")]
	public static void FindAllMissingScripts()
	{
		List<GameObject> objectsWithMissingScripts = new List<GameObject>();

		GameObject[] allObjects = GameObject.FindObjectsOfType<GameObject>();

		foreach (GameObject obj in allObjects)
		{
			if (HasMissingScripts(obj))
			{
				objectsWithMissingScripts.Add(obj);
				Debug.Log($"发现丢失脚本: {obj.name}", obj);
			}
		}

		if (objectsWithMissingScripts.Count == 0)
		{
			Debug.Log("场景中没有发现丢失的脚本！");
		}
		else
		{
			Debug.Log($"共发现 {objectsWithMissingScripts.Count} 个对象有丢失脚本");
		}
	}

	private static bool HasMissingScripts(GameObject obj)
	{
		Component[] components = obj.GetComponents<Component>();
		foreach (Component component in components)
		{
			if (component == null)
			{
				return true;
			}
		}
		return false;
	}

	// 编辑器窗口版本
	[MenuItem("Tools/一键清理/丢失脚本清理器 &m")]
	public static void ShowWindow()
	{
		GetWindow<DestroyUnValidScript>("丢失脚本清理器");
	}

	private void OnGUI()
	{
		GUILayout.Label("丢失脚本清理工具", EditorStyles.boldLabel);
		GUILayout.Space(10);

		if (GUILayout.Button("扫描场景中的丢失脚本"))
		{
			FindAllMissingScripts();
		}

		if (GUILayout.Button("移除选中对象的丢失脚本"))
		{
			RemoveMissingScriptsFromSelection();
		}

		if (GUILayout.Button("移除场景所有丢失脚本"))
		{
			if (EditorUtility.DisplayDialog("确认", "确定要移除场景中所有丢失的脚本吗？", "确定", "取消"))
			{
				RemoveAllMissingScripts();
			}
		}

		GUILayout.Space(10);
		GUILayout.Label("快捷键: Alt + M", EditorStyles.miniLabel);
	}
}
#endif
