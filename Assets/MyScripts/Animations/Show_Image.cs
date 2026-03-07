using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;

public class Show_Image : MonoBehaviour
{

	public bool Completed = false;
    void Start()
	{
		//if (debugPrint) Debug.Log("Start Debug");/////////////////

		if (this.GetComponent<SpriteRenderer>()==null&& this.GetComponent<TextMesh>() == null)
		{
			if(isFather==false)
			{
				this.enabled = false;
				return;
			}
			else
			{
				notImage = true;
			}
		}
		if(!notImage)
		{
			if (this.GetComponent<SpriteRenderer>())
			{
				OriAlpha = this.GetComponent<SpriteRenderer>().color.a;
				OriR = OoriR = this.GetComponent<SpriteRenderer>().color.r;
				OriG = OoriG = this.GetComponent<SpriteRenderer>().color.g;
				OriB = OoriB = this.GetComponent<SpriteRenderer>().color.b;
			}
			if (this.GetComponent<TextMesh>())
			{
				OriAlpha = this.GetComponent<TextMesh>().color.a;
				OriR = OoriR = this.GetComponent<TextMesh>().color.r;
				OriG = OoriG = this.GetComponent<TextMesh>().color.g;
				OriB = OoriB = this.GetComponent<TextMesh>().color.b;
			}
		}

		if (!DoNotInvisibleAtStart)
		{
			if (!notImage)
			{
				if (this.GetComponent<SpriteRenderer>())
					this.GetComponent<SpriteRenderer>().color = new Color(OriR, OriG, OriB, 0);
				if (this.GetComponent<TextMesh>())
					this.GetComponent<TextMesh>().color = new Color(OriR, OriG, OriB, 0);
			}
		}
    }
	public float OriAlpha, OriR, OriG, OriB,OoriR,OoriG,OoriB;

	//Vector3 OriScale;
	bool notImage;

	public bool DoNotInvisibleAtStart;
	[HideInInspector]
	public bool ImmediateOn;//0
	[HideInInspector]
	public bool ImmediateOff;//1
	[HideInInspector]
	public bool OffFromHalf;//2
	//[HideInInspector]
	public bool OffFromVisible;//3
	//[HideInInspector]
	public bool OnFromInvisible;//4
	[HideInInspector]
	public bool OnFromHalf;//5
	[HideInInspector]
	public bool OnToHalf;//6

	public bool isFather;

    // Update is called once per frame
	void AllFalse()
	{
		ImmediateOn = false;
		ImmediateOff = false;
		OffFromHalf = false;
		OffFromVisible = false;
		OnFromInvisible = false;
		OnFromHalf = false;
		OnToHalf = false;

	}
	void SetChild(int i)
	{
		foreach(Transform child in this.transform)
		{
			if(child.GetComponent<Show_Image>())
			{
				if (i == 0) child.GetComponent<Show_Image>().ImmediateOn = true;
				if (i == 1) child.GetComponent<Show_Image>().ImmediateOff = true;
				if (i == 2) child.GetComponent<Show_Image>().OffFromHalf = true;
				if (i == 3) child.GetComponent<Show_Image>().OffFromVisible = true;
				if (i == 4) child.GetComponent<Show_Image>().OnFromInvisible = true;
				if (i == 5) child.GetComponent<Show_Image>().OnFromHalf = true;
				if (i == 6) child.GetComponent<Show_Image>().OnToHalf = true;
			}
		}
	}
    void Update()
	{
		if (ImmediateOn)
		{
			AllFalse();
			StartCoroutine(Anim_Trans_Appear(0));
			if(isFather) SetChild(0);
		}
		if (ImmediateOff)
		{
			AllFalse();
			StartCoroutine(Anim_Trans_Appear(1));
			if (isFather) SetChild(1);
		}
		if (OffFromHalf)
		{
			AllFalse();
			StartCoroutine(Anim_Trans_Appear(2));
			if (isFather) SetChild(2);
		}
		if (OffFromVisible)
		{
			AllFalse();
			StartCoroutine(Anim_Trans_Appear(3));
			if (isFather) SetChild(3);
		}
		if (OnFromInvisible)
		{
			AllFalse();
			StartCoroutine(Anim_Trans_Appear(4));
			if (isFather) SetChild(4);
		}
		if (OnFromHalf)
		{
			AllFalse();
			StartCoroutine(Anim_Trans_Appear(5));
			if (isFather) SetChild(5);
		}
		if (OnToHalf)
		{
			AllFalse();
			StartCoroutine(Anim_Trans_Appear(6));
			if (isFather) SetChild(6);
		}
	}
	public float fadeTime = 0.5f;

	public bool debugPrint = false;

	IEnumerator Anim_Trans_Appear(int i)
	{
		//if (debugPrint) Debug.Log("Start Corotine");/////////////////

		Completed = false;

		if (notImage) // 非图像者，等待时长后Complete
		{
			yield return new WaitForSeconds(fadeTime);
			Completed = true;
		}
		else // 图像的淡入淡出
		{
			if (fadeTime <= 0 || i == 0 || i == 1)  // 立即变色
			{
				if(this.GetComponent<Trigger_Button_Base>()!=null)
				{
					if(this.GetComponent<Trigger_Button_Base>().NotReady|| this.GetComponent<Trigger_Button_Base>().DISABLE) // 立即转换：就是将按钮设为灰色或白色
					{
						OriR = OriG = OriB = 0.4f;
					}
					else
					{
						OriR = OriG = OriB = 1f;
					}
				}

				if (i == 0 || i == 4 || i == 5) //点亮
				{
					if (this.GetComponent<SpriteRenderer>())
						this.GetComponent<SpriteRenderer>().color = new Color(OriR, OriG, OriB, OriAlpha);
					if (this.GetComponent<TextMesh>())
						this.GetComponent<TextMesh>().color = new Color(OriR, OriG, OriB, OriAlpha);
				}
				if (i == 1 || i == 2 || i == 3) //变暗
				{
					if (this.GetComponent<SpriteRenderer>())
						this.GetComponent<SpriteRenderer>().color = new Color(OriR, OriG, OriB, 0);
					if (this.GetComponent<TextMesh>())
						this.GetComponent<TextMesh>().color = new Color(OriR, OriG, OriB, 0);
				}
				if (i == 6)
				{
					if (this.GetComponent<SpriteRenderer>())
						this.GetComponent<SpriteRenderer>().color = new Color(OriR, OriG, OriB, 0.5f * OriAlpha);
					if (this.GetComponent<TextMesh>())
						this.GetComponent<TextMesh>().color = new Color(OriR, OriG, OriB, 0.5f * OriAlpha);
				}
			}
			else  // 渐变过程
			{
				float startTime = Time.time;
				float trans = 0;

				float startTrans = 0;

				if (this.GetComponent<SpriteRenderer>())
					startTrans = this.GetComponent<SpriteRenderer>().color.a;
				else if (this.GetComponent<TextMesh>())
					startTrans = this.GetComponent<TextMesh>().color.a;


				while (!Mathf.Approximately(trans, 1f))
				{
					if (this.GetComponent<Trigger_Button_Base>() != null)
					{
						if (this.GetComponent<Trigger_Button_Base>().NotReady|| this.GetComponent<Trigger_Button_Base>().DISABLE)
						{
							OriR = OriG = OriB = 0.4f;
						}
						else
						{
							OriR = OriG = OriB = 1f;
						}
					}
					float NowTime = Time.time - startTime;
					trans = NowTime / fadeTime;
					trans = Mathf.Clamp(trans, 0f, 1f);

					Color NowColor = Color.clear;
					if (i == 6) NowColor = new Color(OriR, OriG, OriB, (1f - (trans * 0.5f)) * OriAlpha);
					else if (i == 5) NowColor = new Color(OriR, OriG, OriB, (0.5f + trans / 2) * OriAlpha);
					else if (i == 4) NowColor = new Color(OriR, OriG, OriB, startTrans+ trans * (OriAlpha - startTrans)); // 点亮
					else if (i == 2) NowColor = new Color(OriR, OriG, OriB, (0.5f - trans / 2) * OriAlpha);
					else if (i == 3) NowColor = new Color(OriR, OriG, OriB, (1f - trans) * startTrans);           // 只有3、4是要用的（柔和渐变）

					if (NowColor != Color.clear)
					{
						if (this.GetComponent<SpriteRenderer>())
							this.GetComponent<SpriteRenderer>().color = NowColor;
						if (this.GetComponent<TextMesh>())
							this.GetComponent<TextMesh>().color = NowColor;
					}
					yield return null;
				}
			}
			Completed = true;

		}


	}
}











