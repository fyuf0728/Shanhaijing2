using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Show_Image : MonoBehaviour
{
	public bool Completed = false;
    void Start()
    {
        if(this.GetComponent<SpriteRenderer>()==null&& this.GetComponent<TextMesh>() == null)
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
				OriR = this.GetComponent<SpriteRenderer>().color.r;
				OriG = this.GetComponent<SpriteRenderer>().color.g;
				OriB = this.GetComponent<SpriteRenderer>().color.b;
			}
			if (this.GetComponent<TextMesh>())
			{
				OriAlpha = this.GetComponent<TextMesh>().color.a;
				OriR = this.GetComponent<TextMesh>().color.r;
				OriG = this.GetComponent<TextMesh>().color.g;
				OriB = this.GetComponent<TextMesh>().color.b;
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
	public float OriAlpha,OriR,OriG,OriB;

	//Vector3 OriScale;
	bool notImage;

	public bool DoNotInvisibleAtStart;
	[HideInInspector]
	public bool ImmediateOn;//0
	[HideInInspector]
	public bool ImmediateOff;//1
	[HideInInspector]
	public bool OffFromHalf;//2
	[HideInInspector]
	public bool OffFromVisible;//3
	[HideInInspector]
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
			if(!notImage) StartCoroutine(Anim_Trans_Appear(0));
			if(isFather) SetChild(0);
		}
		if (ImmediateOff)
		{
			AllFalse();
			if (!notImage) StartCoroutine(Anim_Trans_Appear(1));
			if (isFather) SetChild(1);
		}
		if (OffFromHalf)
		{
			AllFalse();
			if (!notImage) StartCoroutine(Anim_Trans_Appear(2));
			if (isFather) SetChild(2);
		}
		if (OffFromVisible)
		{
			AllFalse();
			if (!notImage) StartCoroutine(Anim_Trans_Appear(3));
			if (isFather) SetChild(3);
		}
		if (OnFromInvisible)
		{
			AllFalse();
			if (!notImage) StartCoroutine(Anim_Trans_Appear(4));
			if (isFather) SetChild(4);
		}
		if (OnFromHalf)
		{
			AllFalse();
			if (!notImage) StartCoroutine(Anim_Trans_Appear(5));
			if (isFather) SetChild(5);
		}
		if (OnToHalf)
		{
			AllFalse();
			if (!notImage) StartCoroutine(Anim_Trans_Appear(6));
			if (isFather) SetChild(6);
		}
	}
	public float fadeTime = 0.5f;
	IEnumerator Anim_Trans_Appear(int i)
	{
		Completed = false;
		if (fadeTime <= 0||i==0||i==1)
		{
			if (i == 0||i==4||i==5)
			{
				if (this.GetComponent<SpriteRenderer>())
					this.GetComponent<SpriteRenderer>().color = new Color(OriR,OriG,OriB, OriAlpha);
				if (this.GetComponent<TextMesh>())
					this.GetComponent<TextMesh>().color = new Color(OriR, OriG, OriB, OriAlpha);
			}
			if (i == 1 || i == 2 || i == 3)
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
		else
		{
			float startTime = Time.time;
			float trans = 0;
			while (!Mathf.Approximately(trans, 1f))
			{
				//Debug.Log($"{appear},{disappear}-----------{trans}");

				float NowTime = Time.time - startTime;
				trans = NowTime / fadeTime;
				trans = Mathf.Clamp(trans, 0f, 1f);

				Color NowColor = Color.clear;
				if (i == 6) NowColor = new Color(OriR, OriG, OriB, (1f - (trans * 0.5f)) * OriAlpha);
				else if (i == 5) NowColor = new Color(OriR, OriG, OriB, (0.5f + trans / 2) * OriAlpha);
				else if (i == 4) NowColor = new Color(OriR, OriG, OriB, trans * OriAlpha);
				else if (i == 2) NowColor = new Color(OriR, OriG, OriB, (0.5f - trans / 2) * OriAlpha);
				else if (i == 3) NowColor = new Color(OriR, OriG, OriB, (1f - trans) * OriAlpha);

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











