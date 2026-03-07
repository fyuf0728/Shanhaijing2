using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cursor_Behavior : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
		LastTime = -1000f;
		ClickParticles = GameObject.Find("Click_Particles");
		maps = GameObject.Find("AdjustCanvas").GetComponent<Set_Display_Mapped>();
		OutBorderleftdown = maps.boarder[16].transform.position;
		OutBorderrightup = maps.boarder[17].transform.position;
	}
	public GameObject clickParticle;
	public GameObject ClickParticles;
	public Set_Display_Mapped maps;
	Vector3 OutBorderleftdown, OutBorderrightup;
	// Update is called once per frame

	public float ParticleGap = 0.5f;
	float LastTime = -1000f;
	public bool isMouse;
	bool NotOutSide()
	{
		if (this.transform.position.x < OutBorderleftdown.x ||
			this.transform.position.y < OutBorderleftdown.y ||
			this.transform.position.x > OutBorderrightup.x ||
			this.transform.position.y > OutBorderrightup.y
			) return false;
		return true;
	}
	public Vector3 CalPos = Vector3.zero;
	private void Update()
	{
		//if (Main_Controller.MouseInput == true)
		//{
		//	if(isMouse)
		//}

		Vector3 Pos = this.transform.position;
		float x = Pos.x, y = Pos.y, z=Pos.z;
		Vector3 ld, ru, ldend, ruend;
		int myBoard = -1;

		if (!isMouse)
		{
			for (int i=0;i<=6;i+=2) // 0 2 4 6
			{
				ld = maps.boarder[i].transform.position;
				ru = maps.boarder[i+1].transform.position;
				if (this.transform.position.x > ld.x &&
					this.transform.position.y > ld.y &&
					this.transform.position.x < ru.x &&
					this.transform.position.y < ru.y
					) //全部在界内
				{
					myBoard = i;
					break;
				}
			}
			if(myBoard>=0)
			{
				ld = maps.boarder[myBoard].transform.position;
				ru = maps.boarder[myBoard + 1].transform.position;
				ldend = maps.boarder[myBoard + 8].transform.position;
				ruend = maps.boarder[myBoard + 9].transform.position;
				x = ldend.x + (ruend.x - ldend.x) * (Pos.x - ld.x) / (ru.x - ld.x);
				y = ldend.y + (ruend.y - ldend.y) * (Pos.y - ld.y) / (ru.y - ld.y);
				//		x = Adjust.Bl + (Adjust.BTl - Adjust.Bl) * (Pos.x - Adjust.Bl) / (Adjust.BmidV - Adjust.Bl);
				//		y = Adjust.BTh + (Adjust.Bu - Adjust.BTh) * (Pos.y - Adjust.BmidH) / (Adjust.Bu - Adjust.BmidH);
			}



			//if (Pos.y > Adjust.BmidH) // 12象限
			//{
			//	if (Pos.x < Adjust.BmidV) // 左上象限，对应Bl,BTl;Bu,BTh（映射原型：Bl,BmidV;Bu,BmidH）
			//	{
			//		x = Adjust.Bl + (Adjust.BTl - Adjust.Bl) * (Pos.x - Adjust.Bl) / (Adjust.BmidV - Adjust.Bl);
			//		y = Adjust.BTh + (Adjust.Bu - Adjust.BTh) * (Pos.y - Adjust.BmidH) / (Adjust.Bu - Adjust.BmidH);
			//	}
			//	else					// 右上象限，对应BTl,BTr;Bu,BTh（映射原型：BmidV,Br;Bu,BmidH）
			//	{
			//		x = Adjust.BTl + (Adjust.BTr - Adjust.BTl) * (Pos.x - Adjust.BmidV) / (Adjust.Br - Adjust.BmidV);
			//		y = Adjust.BTh + (Adjust.Bu - Adjust.BTh) * (Pos.y - Adjust.BmidH) / (Adjust.Bu - Adjust.BmidH);
			//	}
			//}
			//else
			//{
			//	if (Pos.x < Adjust.BmidV) // 左下象限，对应BTr,Br;Bu,BTh（映射原型：Bl,BmidV;BmidH,Bd）
			//	{
			//		x = Adjust.BTr + (Adjust.Br - Adjust.BTr) * (Pos.x - Adjust.Bl) / (Adjust.BmidV - Adjust.Bl);
			//		y = Adjust.BTh + (Adjust.Bu - Adjust.BTh) * (Pos.y - Adjust.Bd) / (Adjust.BmidH - Adjust.Bd);
			//	}
			//	else                    // 右下象限，对应BTl,BTr;BTh,Bd（映射原型：BmidV,Br;BmidH,Bd）
			//	{
			//		x = Adjust.BTl + (Adjust.BTr - Adjust.BTl) * (Pos.x - Adjust.BmidV) / (Adjust.Br - Adjust.BmidV);
			//		y = Adjust.Bd + (Adjust.BTh - Adjust.Bd) * (Pos.y - Adjust.Bd) / (Adjust.BmidH - Adjust.Bd);
			//	}
			//}

		}


		//x = Mathf.Clamp(x, Adjust.Bl, Adjust.Br);
		//y = Mathf.Clamp(y, Adjust.Bd, Adjust.Bu);


		CalPos = new Vector3(x, y, -20);
		//Debug.Log(CalPos);///////


		// 检测点是否在任意碰撞体内（按层级过滤）
		Collider2D hitCollider = null;
		if (NotOutSide())
			hitCollider = Physics2D.OverlapPoint(CalPos);// this.transform.position);
		//////////////////

		if (hitCollider != null)
		{
			// 通知碰撞体作出反应
			hitCollider.GetComponent<Tuiocr>().Hit=true;
			//Debug.Log("Click___  "+hitCollider.gameObject.name);
		}


		if (Time.time-LastTime>ParticleGap)
		{
			LastTime = Time.time;

			GameObject newParticle = Instantiate(clickParticle) as GameObject;
			newParticle.transform.position = CalPos;
			//////////////////

			newParticle.transform.parent = ClickParticles.transform;
			newParticle.GetComponent<Time_Destroyer>().Father = this.gameObject;
		}
    }
}
