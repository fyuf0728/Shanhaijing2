using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Trigger_Multy_Button_Base : Trigger
{
	[SerializeField]
	public List<Trigger_Board> MyBoards = new List<Trigger_Board> { null, null, null };
	[SerializeField]
	public List<Trigger_Multy_Button_Base> NextButtons = new List<Trigger_Multy_Button_Base> { null, null, null };

	[SerializeField]
	public Color HitButtonColor = Color.grey;
	public Color OriColor;
	public bool DISABLE;
	public virtual void ButtonDownAtFirst() // 按下但并未抬起
	{
		if (GetComponent<SpriteRenderer>())
		{
			OriColor = GetComponent<SpriteRenderer>().color;
			GetComponent<SpriteRenderer>().color = HitButtonColor;
		}
	}
	protected virtual void SetGizmosColor()
	{
		Gizmos.color = Color.yellow;
	}


	protected override void OnClick() // 用来触发Board升起的Button，当点击时结束并触发下一个Button  注意：按钮的Click是OnDistroy!!!!
	{
		if (DISABLE)
		{
            if (GetComponent<Moving_Board>().HasClicked)
                return;
		}
		//StartLifeTime = Time.time;
		if (MyBoards.Count > 0)
			foreach (Trigger_Board b in MyBoards)
			{
				if (b == null) continue;
				b.Click = true;
			}
	}
	[HideInInspector]
	public bool DestroyWithoutNext; // 强制执行一次Destroy\
	//public float StartLifeTime;
	protected override void OnDistroy() // 注意：按钮的Click是OnDistroy!!!!
    {
        if (GetComponent<SpriteRenderer>())
		{
			GetComponent<SpriteRenderer>().color = OriColor;
		}
		if (DISABLE ) return;//|| Time.time - StartLifeTime < 0.5f


		if (DestroyWithoutNext) // 强制执行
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
		else // 普通执行
		{
			if (NextButtons.Count > 0)
				foreach (Trigger_Multy_Button_Base b in NextButtons)
				{
					if (b == null) continue;
					b.Click = true;
				}


			if (MyBoards.Count > 0)
				foreach (Trigger_Board b in MyBoards)
				{
					if (b == null) continue;
					b.Distroy = true;
				}
		}
	}
	protected virtual void OnDrawGizmos()
	{
		//黄线
		if (NextButtons != null && Main_Controller.ShowRelationshipLine && NextButtons.Count > 0)
		{
			SetGizmosColor();
			foreach (Trigger_Multy_Button_Base Next in NextButtons)
			{
				if (Next == null) continue;
				if (Vector3.Equals(this.transform.position, Next.transform.position))
				{
					Gizmos.DrawWireSphere(this.transform.position,
						1f);
				}
				else
				{
					Gizmos.DrawLine(this.transform.position,
						(this.transform.position + 8f * Next.transform.position) / 9f);
					Gizmos.DrawWireSphere((this.transform.position + 8f * Next.transform.position) / 9f,
						0.2f);
				}
			}
		}
		// 红线
		if (MyBoards != null && Main_Controller.ShowRelationshipLine && MyBoards.Count > 0)
		{
			Gizmos.color = Color.red;
			foreach (Trigger_Board b in MyBoards)
			{
				if (b == null) continue;
				if (Vector3.Equals(this.transform.position, b.transform.position))
				{
					Gizmos.DrawWireSphere(this.transform.position,
						2f);
				}
				else
				{
					Gizmos.DrawLine(this.transform.position,
						(this.transform.position + 8f * b.transform.position) / 9f);
					Gizmos.DrawWireSphere((this.transform.position + 8f * b.transform.position) / 9f,
						0.2f);
				}
			}
		}
	}




	static void SmartAdd(List<Trigger_Board> a, Trigger_Board b)
	{
		for (int i = 0; i < a.Count; i++)
		{
			if (EqualityComparer<Trigger_Board>.Default.Equals(a[i], default(Trigger_Board)))
			{
				a[i] = b; // 替换空位置
				return;
			}
		}
		a.Add(b);
	}
	static void SmartAdd(List<Trigger_Multy_Button_Base> a, Trigger_Multy_Button_Base b)
	{
		for (int i = 0; i < a.Count; i++)
		{
			if (EqualityComparer<Trigger_Multy_Button_Base>.Default.Equals(a[i], default(Trigger_Multy_Button_Base)))
			{
				a[i] = b; // 替换空位置
				return;
			}
		}
		a.Add(b);
	}
/*
#if UNITY_EDITOR
	private void Reset()
	{
		if (this.GetComponent<ThreeInterface_Button>())
		{
			ThreeInterface_Button b = this.GetComponent<ThreeInterface_Button>();

			if (b.MyBoard != null) SmartAdd(MyBoards,b.MyBoard);
			if (b.AnotherBoard != null) SmartAdd(MyBoards,b.AnotherBoard);
			if (b.TheThirdBoard != null) SmartAdd(MyBoards,b.TheThirdBoard);

			//if (b.Next_Button != null) SmartAdd(NextButtons,b.Next_Button);
			//if (b.Another_Button != null) SmartAdd(NextButtons,b.Another_Button);
			//if (b.TheThird_Button != null) SmartAdd(NextButtons,b.TheThird_Button);

			DestroyImmediate(b);
		}
		else if (this.GetComponent<TwoInterface_Button>())
		{
			TwoInterface_Button b = this.GetComponent<TwoInterface_Button>();

			if (b.MyBoard != null) SmartAdd(MyBoards,b.MyBoard);
			if (b.AnotherBoard != null) SmartAdd(MyBoards,b.AnotherBoard);

			//if (b.Next_Button != null) SmartAdd(NextButtons,b.Next_Button);
			//if (b.Another_Button != null) SmartAdd(NextButtons,b.Another_Button);
			DestroyImmediate(b);
		}
		else if (this.GetComponent<Board_Button>())
		{
			Board_Button b = this.GetComponent<Board_Button>();

			if (b.MyBoard != null) SmartAdd(MyBoards,b.MyBoard);

			//if (b.Next_Button != null) SmartAdd(NextButtons,b.Next_Button);
			DestroyImmediate(b);
		}
	}
#endif
		*/
}
