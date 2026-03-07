using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Button_Link_Manager : MonoBehaviour
{
#if UNITY_EDITOR

	[SerializeField]
	private List<Trigger_Button_Base> LinkButtons = new List<Trigger_Button_Base> { null, null, null };


	[Header("按钮：按顺序连接表中的按钮")]
	[SerializeField]
	private bool StartLink;

	[Header("按钮：清空表")]
	[SerializeField]
	private bool Clear;

	[Header("按钮：撤回顺序连接表中的连接")]
	[SerializeField]
	private bool UndoLink;

	private void OnValidate()  // 当自身字段修改时候触发
	{
		if (StartLink == true)
		{
			StartLink = false;
			Link_Buttons(false);
		}
		if (UndoLink == true)
		{
			UndoLink = false;
			Link_Buttons(true);
		}
		if (Clear == true)
		{
			Clear = false;
			LinkButtons = new List<Trigger_Button_Base> { null, null, null };
		}
	}
	private void Link_Buttons(bool undo)
	{



		for (int i=0;i<LinkButtons.Count-1;i++)
		{
			if (LinkButtons[i] != null && LinkButtons[i+1]!=null)
			{
				Trigger_Button_Base fore = LinkButtons[i];
				Trigger_Button_Base next = LinkButtons[i+1];

				if (fore == next) continue;


				// 步骤1：记录Undo（Unity识别为“正式编辑操作”，触发蓝色条）
				// 第一个参数：要修改的目标对象（组件/GameObject）；第二个参数：Undo操作名称（自定义）
				Undo.RecordObject(fore, "修改物体持久化!!");


				if(!undo)
				{
					bool flag = false;
					foreach (Trigger_Button_Base nexts in fore.NextButtons)
					{
						if (nexts == null) continue;
						if (next == nexts)
						{
							flag = true;
							break;
						}
					}
					if(flag==false)
					{
						fore.NextButtons.Add(next);
					}
				}
				else
				{
					bool flag = false;
					for (int j = 0; j < fore.NextButtons.Count ; j++)
					{
						Trigger_Button_Base nexts = fore.NextButtons[j];
						if (nexts == null) continue;
						if (next == nexts)
						{
							fore.NextButtons[j] = null;
							flag = true;
							break;
						}
					}
				}

				// 步骤2：标记对象为“脏”，强制Unity序列化到文件
				EditorUtility.SetDirty(fore);

				// ========== 预制体实例额外处理（可选） ==========
				// 若修改的是“场景中的预制体实例”，需确保修改记录到实例的覆盖值中
				if (PrefabUtility.IsPartOfPrefabInstance(fore))
				{
					PrefabUtility.RecordPrefabInstancePropertyModifications(fore);
				}

				// 可选：刷新Inspector面板，立即显示修改后的值
				EditorUtility.SetDirty(fore.gameObject);
				AssetDatabase.Refresh(); // 刷新资源数据库，确保修改写入文件

			}
		}
		if (!undo) Debug.Log("连接已完成");
		if (undo) Debug.Log("撤回已完成");


	}

#endif
}
