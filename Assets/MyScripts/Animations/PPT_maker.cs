using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PPT_maker : MonoBehaviour
{
    // Start is called before the first frame update

	public enum PPT_kind
	{
		loop = 0,
		father = 1,
	}
	public PPT_kind kind;
	public bool start,stop,on,Click;
	public float timeGap = 0.5f;
	public float EndtimeGap = 0.5f,minClickTime=0.2f;
	public bool whiteText;

	public bool needClick = false;

	int childNum;
	float startTime;
	int nowChild;
	bool loopOver;
	public bool DontInvisibleFirst;

    void Start()
	{
		childNum = this.transform.childCount;
		if (kind == PPT_kind.loop)
		{
			Invisible_All_Child();
			if (DontInvisibleFirst)
			{
				this.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
				try
				{
					foreach (Transform text in this.transform.GetChild(0))
					{
						if (text.GetComponent<TextMesh>())
							text.GetComponent<TextMesh>().color = new Color((whiteText)?1:0, (whiteText)?1:0, (whiteText)?1:0, 0);
					}
				}
				catch {}
			}
		}
		//Sound = GameObject.Find("Sound_Player").GetComponent<Sound_Effect_Player>();
	}
	//public Sound_Effect_Player Sound;
	void Invisible_All_Child()
	{
		if (childNum == 0) return;
		for (int i = 0; i < childNum; i++)
		{
			this.transform.GetChild(i).gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0);
			try
			{
				foreach(Transform text in this.transform.GetChild(i))
				{
					if (text.GetComponent<TextMesh>())
						text.GetComponent<TextMesh>().color = new Color((whiteText)?1:0, (whiteText)?1:0, (whiteText)?1:0, 0);
				}
			}
			catch {}
		}
	}
	void Invisible_All_Child_Slow()
	{
		if (childNum == 0) return;
		for (int i = 0; i < childNum; i++)
		{
			StartCoroutine(Anim_Trans_Appear(-1, i));
		}
	}


	// Update is called once per frame
	public bool smallSound = false;
	void Update()
    {
        //当Start开启时，进入循环
		if(start==true)
		{
			start = false;
			if (on == false) //避免反复启动
			{
				on = true;

				//初始化

				if (kind == PPT_kind.loop)
				{
					if(childNum==0)
					{
						on = false;
						return;
					}
					else
					{
						nowChild = 0;
						Invisible_All_Child();
						if(DontInvisibleFirst)
						{
							this.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
							try
							{
								foreach (Transform text in this.transform.GetChild(0))
								{
									if (text.GetComponent<TextMesh>())
										text.GetComponent<TextMesh>().color = new Color((whiteText)?1:0, (whiteText)?1:0, (whiteText)?1:0, 0);
								}
							}
							catch {}
						}
						StartCoroutine(Anim_Trans_Appear(0, -1));
						startTime = Time.time; //这个 startTime 负责的是 Click 和 End，不能改。
						loopOver = false;
					}
				}
			}

		}
		if(on==true)
		{
			if (kind==PPT_kind.loop)
			{
				if (loopOver == false)
				{
					if (Time.time - startTime <= minClickTime) Click = false;
					if(Time.time-startTime>=timeGap&&(!needClick||(needClick&&Click))) //若需要click则必先click，也有gap
					{
						//if (smallSound) Sound.PlayClickSound("slight");
						//else Sound.PlayClickSound("swash");

						Click = false;
						startTime = Time.time;
						nowChild++;

						if(nowChild>=childNum)
						{
							loopOver = true;
							if (nowChild == 1) StartCoroutine(Anim_Trans_Appear(-1, 0)); //防止一共只有一张照片
						}
						else
						{
							StartCoroutine(Anim_Trans_Appear(nowChild, nowChild - 1));
						}
					}
				}
				else
				{
					if (Time.time - startTime >= EndtimeGap)
					{
						startTime = Time.time;
						if(nowChild!=1) StartCoroutine(Anim_Trans_Appear(0, nowChild - 1)); //防止一共只有一张照片
						else StartCoroutine(Anim_Trans_Appear(0, -1));
						nowChild = 0;
						loopOver = false;
					}
				}


			}
		}

		if(stop==true)  //外部指令停止
		{
			stop = false;
			if (on == true)
			{
				on = false;
				if (kind == PPT_kind.loop)
				{
					Invisible_All_Child_Slow();
				}

			}
		}
    }
	public float fadeTime=0.5f;
	public int nowChildID;
	IEnumerator Anim_Trans_Appear(int appear,int disappear)
	{
		//Debug.Log($"START!!!-{appear},{disappear}-----{this.gameObject.name}---{Time.time}");

		if (fadeTime<=0)
		{
			if (appear != -1)
			{
				this.transform.GetChild(appear).gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
				try
				{
					foreach (Transform text in this.transform.GetChild(appear))
					{
						if (text.GetComponent<TextMesh>())
							text.GetComponent<TextMesh>().color = new Color((whiteText)?1:0, (whiteText)?1:0, (whiteText)?1:0, 1);
					}
				}
				catch { }
				nowChildID = appear;
			}
			if (disappear != -1)
			{
				this.transform.GetChild(disappear).gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0);
				try
				{
					foreach (Transform text in this.transform.GetChild(disappear))
					{
						if (text.GetComponent<TextMesh>())
							text.GetComponent<TextMesh>().color = new Color((whiteText)?1:0, (whiteText)?1:0, (whiteText)?1:0, 0);
					}
				}
				catch { }
			}
		}
		else
		{
			float startTime = Time.time;
			float trans = 0;
			while (!Mathf.Approximately(trans,1f))
			{
				//Debug.Log($"{appear},{disappear}-----------{trans}");

				float NowTime = Time.time - startTime;
				trans = NowTime / fadeTime;
				trans = Mathf.Clamp(trans, 0f, 1f);
				if (appear != -1)
				{
					if (disappear != -1)
					{
						this.transform.GetChild(appear).gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.5f + trans / 2);
						try
						{
							foreach (Transform text in this.transform.GetChild(appear))
							{
								if (text.GetComponent<TextMesh>())
									text.GetComponent<TextMesh>().color = new Color((whiteText)?1:0, (whiteText)?1:0, (whiteText)?1:0, 0.5f + trans / 2);
							}
						}
						catch { }
					}
					else
					{
						this.transform.GetChild(appear).gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, trans);
						try
						{
							foreach (Transform text in this.transform.GetChild(appear))
							{
								if (text.GetComponent<TextMesh>())
									text.GetComponent<TextMesh>().color = new Color((whiteText)?1:0, (whiteText)?1:0, (whiteText)?1:0, trans);
							}
						}
						catch { }
					}
					nowChildID = appear;
				}
				if(disappear!=-1)
				{
					if (disappear != -1)
					{
						this.transform.GetChild(disappear).gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.5f - trans / 2);
						try
						{
							foreach (Transform text in this.transform.GetChild(disappear))
							{
								if (text.GetComponent<TextMesh>())
									text.GetComponent<TextMesh>().color = new Color((whiteText)?1:0, (whiteText)?1:0, (whiteText)?1:0, 0.5f - trans / 2);
							}
						}
						catch { }
					}
					else
					{
						this.transform.GetChild(disappear).gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1f - trans);
						try
						{
							foreach (Transform text in this.transform.GetChild(disappear))
							{
								if (text.GetComponent<TextMesh>())
									text.GetComponent<TextMesh>().color = new Color((whiteText)?1:0, (whiteText)?1:0, (whiteText)?1:0, 1f - trans);
							}
						}
						catch { }
					}
				}
				yield return null;
			}
		}
	}
}
