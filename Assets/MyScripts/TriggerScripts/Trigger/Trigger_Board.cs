using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trigger_Board : Trigger
{
	// Start is called before the first frame update


	[SerializeField] private Vector3 _savedPosition = Vector3.positiveInfinity;
	private Vector3 lastPosition = Vector3.positiveInfinity;
	public Vector3 SavedPosition => _savedPosition;
#if UNITY_EDITOR
	[SerializeField] public bool SavePos = false;
	[SerializeField] public bool ReturnToPos = false;
	[SerializeField] public bool UndoReturn = false;
	private void Reset() //挂载时触发
	{
		if (SavePos == false && Vector3.Equals(_savedPosition, Vector3.positiveInfinity))
		{
			if (GetComponent<Save_Position_Board>())
			{
				var b = GetComponent<Save_Position_Board>();
				if (!Equals(b.SavedPosition, Vector3.positiveInfinity))
				{
					_savedPosition = b.SavedPosition;
					DestroyImmediate(GetComponent<Save_Position_Board>());
				}
			}
			else
			{
				Trigger_Board[] boards = GetComponents<Trigger_Board>();
				foreach (Trigger_Board b in boards)
				{
					if (!Equals(b.SavedPosition, Vector3.positiveInfinity)) _savedPosition = b.SavedPosition;
				}
				if (Equals(_savedPosition, Vector3.positiveInfinity))
					_savedPosition = transform.position;
			}

			SavePos = true;
		}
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
	private void OnValidate()
	{
		DebugPos();
	}
	public void DebugPos()
	{
		if (SavePos == false)
		{
			_savedPosition = transform.position;
			SavePos = true;
		}
		if (ReturnToPos == true)
		{
			if (transform.position != _savedPosition)
			{
				lastPosition = transform.position;
				transform.position = _savedPosition;
			}
			ReturnToPos = false;
		}
		if (UndoReturn == true)
		{
			if (!Equals(lastPosition, Vector3.positiveInfinity))
			{
				transform.position = lastPosition;
			}
			UndoReturn = false;
		}
	}
#endif

	// ---------------  编辑器代码  --------------- // 

	Vector3 DistroyPosition;
	protected virtual void Start()
	{
		DistroyPosition = this.transform.position;
	}
	float lastClickTime=-100f, lastDestroyTime=-100f, MinGap = 0.5f;
	protected bool OKTime;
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
		this.transform.position = SavedPosition;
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
}
