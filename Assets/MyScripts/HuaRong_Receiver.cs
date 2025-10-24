using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class HuaRong_Receiver : Message_Receiver
{
	[SerializeField]
	private Transform PosLeftUp, PosRight, PosDown; // 测量主板长度
	private Vector3[,] Pos = new Vector3[3, 3];
	private int[,] Value = new int[3, 3];
	private void Start()
	{
		float x = Mathf.Abs(PosRight.position.x - PosLeftUp.position.x) / 2f;
		float y = Mathf.Abs(PosDown.position.y - PosLeftUp.position.y) / 2f;
		for (int i = 0; i < 3; i++)
			for (int j = 0; j < 3; j++)
			{
				Pos[i, j] = PosLeftUp.position + new Vector3(x * i, -y * j, 0);
			}
		Send_Message_Button[] buttons = GetComponentsInChildren<Send_Message_Button>();
		foreach(Send_Message_Button b in buttons)
		{
			Vector3 nowPos = b.transform.position;
			int minID = NearestPoint(nowPos);
			Value[(minID - 1) % 3, (minID - 1) / 3] = b.ID;
			Debug.Log($">> Place {minID} 's ID is {b.ID}");
		}
	}
	public override void Receive_Message(int a,Send_Message_Button b) // 华容道
	{
		int x = -1, y = -1;
		int aimx = -1, aimy = -1;
		for (int i = 0; i < 3; i++)
			for (int j = 0; j < 3; j++)
			{
				if(Value[i, j] == b.ID)
				{
					x = i;y = j;break;
				}
			}
		if (x < 0 || y < 0) return;
		for (int i = 0; i < 3; i++)
			for (int j = 0; j < 3; j++)
			{
				if (Value[i, j] == 0 && Abs(x - i) + Abs(y - j) == 1)
				{
					aimx = i; aimy = j; break;
				}
			}
		if (aimx < 0 || aimy < 0) return;

		Simple_Move move = b.GetComponent<Simple_Move>();
		move.OriPosition = Pos[x, y];
		move.AimPosition = Pos[aimx, aimy];
		Value[x, y] = 0;
		Value[aimx, aimy] = b.ID;
		move.start = true;

		bool winFlag = true;
		for (int aa = 1; aa <= 8; aa++)
		{
			int i = (aa - 1) % 3;
			int j = (aa - 1) / 3;
			if (Value[i, j] != aa)
			{
				winFlag = false;
			}
		}
		if (winFlag == true)
		{
			Debug.Log("WIN!!!"); //////////////////// ------------- 这里贴解锁代码 ------------- /////////////////
		}
	}
	private int NearestPoint(Vector3 nowPos)
	{
		float mindis = Dis(Pos1To9(1), nowPos);
		int minID = 1;
		for (int i = 2; i <= 9; i++)
		{
			if (Dis(Pos1To9(i), nowPos) < mindis)
			{
				mindis = Dis(Pos1To9(i), nowPos);
				minID = i;
			}
		}
		return minID;
	}
	private Vector3 Pos1To9(int a)
	{
		int i = (a - 1) % 3;
		int j = (a - 1) / 3;
		return Pos[i, j];
	}
	private float Dis(Vector3 a, Vector3 b)
	{
		return (a - b).magnitude;
	}
	private int Abs(int a)
	{
		return (a > 0) ? a : -a;
	}
}
