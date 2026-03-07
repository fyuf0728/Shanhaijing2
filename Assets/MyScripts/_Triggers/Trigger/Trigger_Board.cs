using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class Trigger_Board : Trigger
{
	[SerializeField] private Vector3 _savedPosition = Vector3.positiveInfinity;
	[SerializeField] private Vector3 _editPosition = Vector3.positiveInfinity;
	public Vector3 SavedPosition => _savedPosition;
	public Vector3 EditPosition => _editPosition;

	//public bool LOCK = false;

#if UNITY_EDITOR
	[Header("按钮：存储 游戏运行时 位置")]
	//[HideInInspector]
	public bool SavePlayModePos = false;
	[Header("按钮：存储 编辑器模式 位置")]
	//[HideInInspector]
	public bool SaveEditModePos = false;

	[Space(2)]
	[Header("按钮_____移动至 [ 游戏运行时 ] 位置")]
	public bool ReturnToPlayModePos = false;

	[Space(2)]
	[Header("按钮_____移动至 [ 编辑器模式 ] 位置")]
	public bool ReturnToEditModePos = false;


	public bool Debug_Print;

	private void set_pos_dirty(bool isEdit)
	{
		// 步骤1：记录Undo（Unity识别为“正式编辑操作”，触发蓝色条）
		// 第一个参数：要修改的目标对象（组件/GameObject）；第二个参数：Undo操作名称（自定义）
		Undo.RecordObject(this, "修改物体持久化!!");


		if (isEdit) _editPosition = this.transform.position;
		else _savedPosition = this.transform.position;

		if (Debug_Print) Debug.Log(this.name + " Set_Edit_Pos1 " + "last edit pos:" + _editPosition);


		// 步骤2：标记对象为“脏”，强制Unity序列化到文件
		EditorUtility.SetDirty(this);

		// ========== 预制体实例额外处理（可选） ==========
		// 若修改的是“场景中的预制体实例”，需确保修改记录到实例的覆盖值中
		if (PrefabUtility.IsPartOfPrefabInstance(this))
		{
			PrefabUtility.RecordPrefabInstancePropertyModifications(this);
		}

		// 可选：刷新Inspector面板，立即显示修改后的值
		EditorUtility.SetDirty(this.gameObject);
		AssetDatabase.Refresh(); // 刷新资源数据库，确保修改写入文件
	}
	public void Set_Edit_Pos()
	{
		if (Debug_Print) Debug.Log(this.name + " Set_Edit_Pos " + "first edit pos:" + _editPosition+" save pos: "+_savedPosition);

		if (transform.parent != null && this.transform.parent.GetComponent<Trigger_Board>() != null) return; //打一个小补丁：用来规范直接子级的移动。
		if (transform.parent != null && transform.parent.parent != null && this.transform.parent.parent.GetComponent<Trigger_Board>() != null) return; //打一个小补丁：用来规范直接子级的移动。

		if (Equals(_editPosition, Vector3.positiveInfinity))
		{
			set_pos_dirty(true);
			return;
		}
		if (Equals(_savedPosition, this.transform.position)) return; //打一个小补丁：用来规范强制进入其他模式后旧数据被覆盖。
		set_pos_dirty(true);
		if (Debug_Print) Debug.Log(this.name + " Set_Edit_Pos2 " + "last edit pos:" + _editPosition);
	}
	public void Set_Saved_Pos()
	{
		if (Debug_Print) Debug.Log(this.name + " Set_Saved_Pos " + " edit pos:" + _editPosition + "first save pos: " + _savedPosition);
		if (transform.parent != null&&this.transform.parent.GetComponent<Trigger_Board>() != null) return;
		if (transform.parent != null && transform.parent.parent != null&&this.transform.parent.parent.GetComponent<Trigger_Board>() != null) return; //打一个小补丁：用来规范直接子级的移动。

		if (Equals(_savedPosition, Vector3.positiveInfinity))
		{
			set_pos_dirty(false);
			return;
		}
		if (Equals(_editPosition, this.transform.position)) return; //打一个小补丁：用来规范强制进入其他模式后旧数据被覆盖。
		set_pos_dirty(false);

		if (Debug_Print) Debug.Log(this.name + " Set_Saved_Pos2 " + "last Saved pos:" + _savedPosition);
	}
	public void Return_ToPlayModePos()
	{
		//if (LOCK) return;
		if (Debug_Print) Debug.Log(this.name + " Return_ToSavedPos " + " edit pos:" + _editPosition + "save pos: " + _savedPosition);

		if (transform.parent != null && this.transform.parent.GetComponent<Trigger_Board>() != null) return;
		if (transform.parent != null && transform.parent.parent != null && this.transform.parent.parent.GetComponent<Trigger_Board>() != null) return; //打一个小补丁：用来规范直接子级的移动。
		if (!Equals(_savedPosition, Vector3.positiveInfinity))
		{
			transform.position = _savedPosition;
			if (Debug_Print) Debug.Log(this.name + " Return_ToSavedPos " + "SUCCESS" + transform.position + "save pos: " + _savedPosition);
		}
	}
	public void Return_ToEditModePos()
	{
		//if (LOCK) return;
		if (Debug_Print) Debug.Log(this.name + " Return_ToEditPos " + " edit pos:" + _editPosition + "save pos: " + _savedPosition);

		if (transform.parent != null && this.transform.parent.GetComponent<Trigger_Board>() != null) return;
		if (transform.parent != null && transform.parent.parent != null && this.transform.parent.parent.GetComponent<Trigger_Board>() != null) return; //打一个小补丁：用来规范直接子级的移动。
		if (!Equals(_editPosition, Vector3.positiveInfinity))
		{
			transform.position = _editPosition;
			if (Debug_Print) Debug.Log(this.name + " Return_ToEditPos " + "SUCCESS" + transform.position + "Edit pos: " + _editPosition);
		}
	}

	private void Reset() //挂载时触发
	{
		
		// 自动添加需要的脚本组件
		Add_ShowImage();
	}
	protected virtual void Add_ShowImage()
	{
		if (GetComponent<Show_Image>() == null)
		{
			gameObject.AddComponent<Show_Image>();
			GetComponent<Show_Image>().isFather = true;
		}
	}
	private void OnValidate()  // 当自身字段修改时候触发
	{
		DebugPos();
	}
	public void DebugPos()
	{
		if (SavePlayModePos == true)
		{
			Set_Saved_Pos();
			SavePlayModePos = false;
		}
		if (SaveEditModePos == true)
		{
			Set_Edit_Pos();
			SaveEditModePos = false;
		}
		if (ReturnToPlayModePos == true)
		{
			Return_ToPlayModePos();
			ReturnToPlayModePos = false;
		}
		if (ReturnToEditModePos == true)
		{
			Return_ToEditModePos();
			ReturnToEditModePos = false;
		}
	}
#endif

	// ---------------  以上是编辑器代码  --------------- // 

	Vector3 DistroyPosition;
	protected virtual void Start()
	{
		DistroyPosition = _editPosition;
		if (!(
			(transform.parent != null && transform.parent.GetComponent<Trigger_Board>() != null) ||
			(transform.parent != null && transform.parent.parent != null && transform.parent.parent.GetComponent<Trigger_Board>() != null)))
			this.transform.position = DistroyPosition;
	}
	float lastClickTime=-100f, lastDestroyTime=-100f, MinGap = 0.5f;
	protected bool OKTime;//这个OKTime还用于控制FadeBoard相关动画 
	[HideInInspector]
	public bool DoNotUnable;
	protected override void OnClick()
	{
		if(DoNotUnable)
		{
			DoNotUnable = false;
			OKTime = true;
		}
		else if (Time.time - lastClickTime < MinGap)
		{
			Debug.LogWarning("Click Unabled!! " + this.name);
			OKTime = false;
			return;
		}
		else OKTime = true;

		lastClickTime = Time.time;
		if (!(
			(transform.parent != null && transform.parent.GetComponent<Trigger_Board>() != null) ||
			(transform.parent != null && transform.parent.parent != null && transform.parent.parent.GetComponent<Trigger_Board>() != null)))
			this.transform.position = _savedPosition;
		// 只有父级才有资格移动


		////接下来是防止误触的开局保护代码
		//if (this.GetComponent<Trigger_Button_Base>() != null)
		//{
		//	this.GetComponent<Trigger_Button_Base>().GetReady();
		//	Debug.Log("set time : " + Time.time.ToString() + " my name " + this.name + "button name" + this.name);///////////////

		//}
		//foreach (Transform button in this.transform)
		//{
		//	if (button.GetComponent<Trigger_Button_Base>() != null)
		//	{
		//		Debug.Log("set time : " + Time.time.ToString() + " my name " + this.name + "button name" + button.name);///////////////

		//		button.GetComponent<Trigger_Button_Base>().GetReady();  // 为携带的子按钮记录开始时间
		//	}
		//}
	}
	protected override void OnDistroy()
	{
		if (Time.time - lastDestroyTime < MinGap)
		{
			Debug.LogWarning("Destroy Unabled!! " + this.name);
			OKTime = false;
			return;
		}
		else OKTime = true;

		lastDestroyTime = Time.time;
		OnDistroyChangePosition();
	}
	protected virtual void OnDistroyChangePosition()
	{
		this.transform.position = DistroyPosition;
	}
	public virtual string SetBoardGizmosText()
	{
		return "无特效";
	}
}
