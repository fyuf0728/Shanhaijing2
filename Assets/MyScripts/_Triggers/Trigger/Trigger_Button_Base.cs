using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class Trigger_Button_Base : Trigger
{
	[SerializeField]
	public List<Trigger_Board> MyBoards = new List<Trigger_Board> { null, null, null };
	[SerializeField]
	public List<Trigger_Button_Base> NextButtons = new List<Trigger_Button_Base> { null, null, null };
	[SerializeField]
	public List<Trigger_Button_Base> DisableButtons = new List<Trigger_Button_Base> { };
	[SerializeField]
	public List<Trigger_Button_Base> EnableButtons = new List<Trigger_Button_Base> { };

	[SerializeField]
	//public Color HitButtonColor = Color.grey;
	//public Color OriColor;

	// 这两个颜色不改了，统一白灰。

	public bool DISABLE;
	public bool isAudio_Book;
	float FirstDisableTime = 1f;
	public bool NotReady;

	[Header("一次性按钮（第二次立刻Distroy）")]
	public bool OnlyOnce = false;
	private bool onlyOnceFlag = false;
	[Header("触发时播放他人的 退场动画 (Board)，Distroy无效")]
	public bool SpecialDistroy = false;

	public void GetReady()
	{
		//Debug.Log("name " + this.name + " get ready " + Time.time.ToString());///////////////
		StartLifeTime = Time.time;
		if (GetComponent<SpriteRenderer>())
		{
			GetComponent<SpriteRenderer>().color = Color.gray;
		}
		NotReady = true;
		if(this.gameObject.active)
			StartCoroutine(wait());
	}
	IEnumerator wait()
	{
		yield return new WaitForSeconds(FirstDisableTime);
		if (GetComponent<SpriteRenderer>())
		{
			if(!DISABLE)
				GetComponent<SpriteRenderer>().color = Color.white;
		}
		NotReady = false;
		//Debug.Log("name " + this.name + " OK!! " + Time.time.ToString());///////////////
	}

	public virtual void ButtonDownAtFirst() // 按下但并未抬起
	{
		if (DISABLE) return;

		if (Time.time - StartLifeTime <= FirstDisableTime) return; // 开局保护机制

		if (isAudio_Book) Main_Controller.AudioManager.PlaySoundBook();
		else Main_Controller.AudioManager.PlaySoundClick();

		if (GetComponent<SpriteRenderer>())
		{
			GetComponent<SpriteRenderer>().color = Color.gray;
		}
	}

	protected override void OnClick() // 用来触发Board升起的Button，当点击时结束并触发下一个Button  注意：按钮的Click是OnDistroy!!!!
	{
		if (DISABLE)
		{
			if (GetComponent<Moving_Board>() != null && GetComponent<Moving_Board>().HasClicked)
				return;
		}
		if (OnlyOnce) // 单次触发按钮
		{
			if (onlyOnceFlag == true)
			{
				Distroy = true;
				return;
			}
			else
				onlyOnceFlag = true;
		}

		GetReady();  // 开局保护
		if (MyBoards.Count > 0)
			foreach (Trigger_Board b in MyBoards)
			{
				if (b == null) continue;
				if(SpecialDistroy) b.Distroy = true;
				else b.Click = true;
			}
	}
	[HideInInspector]
	public bool DestroyWithoutNext; // 强制执行一次Destroy，这个是在强制清除全区按钮的板子使用的，优先级最高。
	public float StartLifeTime;
	protected override void OnDistroy() // 注意：按钮的按下是触发OnDistroy!!!!
	{
		if (DestroyWithoutNext) // 强制执行，最高优先级
		{
			Debug.Log("DestroyWithoutNext - " + this.name);
			DestroyWithoutNext = false;
			if (MyBoards.Count > 0)
				foreach (Trigger_Board b in MyBoards)
				{
					if (b == null) continue;
					b.DoNotUnable = true;
					b.Distroy = true;
				}
		}
		else
		{
			if (Time.time - StartLifeTime <= FirstDisableTime) return; // 开局保护机制
			if (DISABLE) return;

			if (GetComponent<SpriteRenderer>())
			{
				GetComponent<SpriteRenderer>().color = Color.white;
			}
			// 普通执行

			if (EnableButtons.Count > 0)
				foreach (Trigger_Button_Base b in EnableButtons)
				{
					if (b == null) continue;
					b.DISABLE = false;
					Debug.Log("ENABLE " + b.name);
					if (b.GetComponent<SpriteRenderer>())
					{
						b.GetComponent<SpriteRenderer>().color = Color.white;
					}
				}

			if (NextButtons.Count > 0)
				foreach (Trigger_Button_Base b in NextButtons)
				{
					if (b == null) continue;
					b.Click = true;
				}


			if (MyBoards.Count > 0)
				foreach (Trigger_Board b in MyBoards)
				{
					if (b == null) continue;
					if (!SpecialDistroy)
						b.Distroy = true;
				}

			if (DisableButtons.Count > 0)
				foreach (Trigger_Button_Base b in DisableButtons)
				{
					if (b == null) continue;
					b.DISABLE = true;

					Debug.Log("DISABLE " + b.name);

					if (b.GetComponent<SpriteRenderer>())
					{
						b.GetComponent<SpriteRenderer>().color = new Color(0.4f, 0.4f, 0.4f);
					}
				}

		}
	}


	//-------- 接下来是显示器的线条绘制 ---------//

	protected string displayText = "触发";
	protected Color BoardLineColor = Color.red;
	protected Color ButtonLineColor = Color.yellow;
	protected float textOffsetY = 0.5f; // 文字在 Y 轴的偏移量

	protected virtual void SetGizmosKind()
	{
		displayText = "触发";
		BoardLineColor = Color.red;
		ButtonLineColor = Color.yellow;
	}
#if UNITY_EDITOR
	protected virtual void OnDrawGizmos()
	{
		Vector3 startPos, endPos, lineMidPoint, textPosition;
		//黄线
		if (NextButtons != null && Main_Controller.ShowRelationshipLine && NextButtons.Count > 0)
		{
			Gizmos.color = ButtonLineColor;
			foreach (Trigger_Button_Base Next in NextButtons)
			{
				if (Next == null) continue;
				SetGizmosKind();
				if (displayText == "收集卡牌达成条件按钮") displayText = "收集卡牌达成条件按钮";

				else Next.SetGizmosKind();//在这里改变线的颜色等，用下一个板子的语句

				if (Vector3.Equals(this.transform.position, Next.transform.position))
				{
					startPos = endPos = this.transform.position;
					textOffsetY = 3f;
					Gizmos.DrawWireSphere(this.transform.position,
						1f);
				}
				else
				{
					startPos = this.transform.position;
					endPos = (this.transform.position + 8f * Next.transform.position) / 9f;
					textOffsetY = 0.5f;

					if(startPos.x>endPos.x || startPos.y < endPos.y) //往上或往左
					{
						endPos = this.transform.position;
						Gizmos.color = new Color(Gizmos.color.r, Gizmos.color.g, Gizmos.color.b, 0.3f);
					}

					startPos = this.transform.position;
					endPos = (this.transform.position + 8f * Next.transform.position) / 9f;
					textOffsetY = 0.5f;

					Gizmos.DrawLine(this.transform.position,
						(this.transform.position + 8f * Next.transform.position) / 9f);
					Gizmos.DrawWireSphere((this.transform.position + 8f * Next.transform.position) / 9f,
						0.2f);
				}

				if(displayText!="触发")
				{
					lineMidPoint = (startPos + endPos) / 2; // 线条中点
					textPosition = lineMidPoint + new Vector3(0, textOffsetY, 0); // 向上偏移

					//绘制文字
					Handles.Label(
						textPosition,
						displayText,  // 要显示的文字内容
						CreateTextStyle(ButtonLineColor) // 文字样式
					);
				}

			}
		}
		// 红线
		if (MyBoards != null && Main_Controller.ShowRelationshipLine && MyBoards.Count > 0)
		{
			Gizmos.color = BoardLineColor;
			foreach (Trigger_Board b in MyBoards)
			{
				if (b == null) continue;
				if (Vector3.Equals(this.transform.position, b.transform.position))
				{
					startPos = endPos = this.transform.position;
					textOffsetY = 3f;
					Gizmos.DrawWireSphere(this.transform.position,
						2f);
				}
				else
				{
					startPos = this.transform.position;
					endPos = (this.transform.position + 8f * b.transform.position) / 9f;
					textOffsetY = 0.5f;

					Gizmos.DrawLine(this.transform.position,
						(this.transform.position + 8f * b.transform.position) / 9f);
					Gizmos.DrawWireSphere((this.transform.position + 8f * b.transform.position) / 9f,
						0.2f);
				}


				displayText = b.SetBoardGizmosText();

				if (displayText != "淡入淡出")
				{

					lineMidPoint = (startPos + endPos) / 2; // 线条中点
					textPosition = lineMidPoint + new Vector3(0, textOffsetY, 0); // 向上偏移
																				  //绘制文字
					Handles.Label(
					textPosition,
					displayText,  // 要显示的文字内容
					CreateTextStyle(BoardLineColor) // 文字样式
					);
				}
			}
		}
		// 白线
		if (EnableButtons != null && Main_Controller.ShowRelationshipLine && EnableButtons.Count > 0)
		{
			Gizmos.color = Color.white;
			foreach (Trigger_Button_Base b in EnableButtons)
			{
				if (b == null) continue;
				if (Vector3.Equals(this.transform.position, b.transform.position))
				{
					startPos = endPos = this.transform.position;
					Gizmos.DrawWireSphere(this.transform.position,
						2f);
				}
				else
				{
					startPos = this.transform.position;
					endPos = (this.transform.position + 8f * b.transform.position) / 9f;

					Gizmos.DrawLine(this.transform.position + new Vector3(0.1f, 0.1f, 0),
						(this.transform.position + 8f * b.transform.position) / 9f + new Vector3(0.1f, 0.1f, 0));
					Gizmos.DrawWireSphere((this.transform.position + 8f * b.transform.position) / 9f,
						0.2f);
				}
			}
		}
		// 黑线
		if (DisableButtons != null && Main_Controller.ShowRelationshipLine && DisableButtons.Count > 0)
		{
			Gizmos.color = new Color(0.4f,0.4f,0.4f);
			foreach (Trigger_Button_Base b in DisableButtons)
			{
				if (b == null) continue;
				if (Vector3.Equals(this.transform.position, b.transform.position))
				{
					startPos = endPos = this.transform.position;
					Gizmos.DrawWireSphere(this.transform.position,
						2f);
				}
				else
				{
					startPos = this.transform.position;
					endPos = (this.transform.position + 8f * b.transform.position) / 9f;

					Gizmos.DrawLine(this.transform.position+new Vector3(0.1f,0.1f,0),
						(this.transform.position + 8f * b.transform.position) / 9f + new Vector3(0.1f, 0.1f, 0));
					Gizmos.DrawWireSphere((this.transform.position + 8f * b.transform.position) / 9f,
						0.2f);
				}
			}
		}
	}
	static public GUIStyle CreateTextStyle(Color? customColor = null)
	{
		GUIStyle textStyle = new GUIStyle();
		textStyle.fontSize = 8;
		textStyle.normal.textColor = customColor ?? Color.white; // 文字颜色（默认用自定义颜色，可传入覆盖）

		// 给文字添加半透明背景，提高可读性
		Texture2D background = new Texture2D(1, 1);
		background.SetPixel(0, 0, new Color(0, 0, 0, 0.2f)); // 黑色半透明背景
		background.Apply();
		textStyle.normal.background = background;

		// 文字居中对齐
		textStyle.alignment = TextAnchor.MiddleCenter;

		// 文字内边距（避免文字贴紧背景边缘）
		textStyle.padding = new RectOffset(5, 5, 2, 2);

		return textStyle;
	}
# endif
}
