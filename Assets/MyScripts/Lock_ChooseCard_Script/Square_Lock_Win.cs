using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Square_Lock_Win : Trigger_Button_Base
{
	public Choose_Card_Lock[] c;
	public bool Win;
	private bool startWin, HasWrong = false;
	private bool[] Correct = new bool[11];
	public Trigger_Button_Base[] CorrectButtons = new Trigger_Button_Base[11];
	public GameObject Text;
	public bool IsWin()
	{
		if (Correct[1] == true && Correct[2] == true && Correct[3] == true && Correct[4] == true && Correct[5] == true)
			return true;
		return false;
	}
	protected override void Update()
	{
		base.Update();

		int num = 0, endnum = 0;
		for (int i = 1; i <= 10; i++)
		{
			if (c[i].Choosen) num++;
			if (c[i].End) endnum++;
		}


		if (Win == false && (IsWin() == true || endnum >= 9) && startWin == false)
		{
			startWin = true;
			StartCoroutine("StartWin");
		}


		//if (num == 1)
		//{
		//	if (c[1].Choosen) Text.GetComponent<TextMesh>().text = "传说中，来自西方的\"图图尔·休\"\n曾前往玛雅人的故乡";
		//	else if (c[2].Choosen) Text.GetComponent<TextMesh>().text = "玛雅文明种植四色玉米\n作为人民的食物与神物";
		//	else if (c[3].Choosen) Text.GetComponent<TextMesh>().text = "史书中，扶桑国土上\n遍布\"红果桐叶\"的扶桑树";
		//	else if (c[4].Choosen) Text.GetComponent<TextMesh>().text = "史书中，扶桑国\n称呼贵族为\"对卢\"";
		//	else if (c[5].Choosen) Text.GetComponent<TextMesh>().text = "和尚慧深\n曾去扶桑国传播佛教";
		//	else if (c[6].Choosen) Text.GetComponent<TextMesh>().text = "一位无妻无儿的旅人\n在古代玛雅被视若神明";
		//}
		//else
		//{
		//	if (HasWrong) Text.GetComponent<TextMesh>().text = "连线错误\n点击两张卡片再次连线";
		//	else Text.GetComponent<TextMesh>().text = "点击两张卡片即可连线";
		//}

		if (num >= 2)
		{
			HasWrong = true;
			for (int i = 1; i <= 5; i++)
				if (c[i].Choosen == true && c[i + 5].Choosen == true)
				{
					Main_Controller.AudioManager.PlaySoundCorrect();

					CorrectButtons[i].Click = true;
					Correct[i] = true;
					//MyBoards[0].Distroy = true;
					c[i].End = true;
					c[i + 5].End = true;
					HasWrong = false;
				}

			for (int i = 1; i <= 10; i++)
			{
				if (c[i].Choosen)
				{
					c[i].CanCancel = true;
					c[i].ChangeChoose();
					c[i].CanCancel = false;
				}
			}
		}
	}
	IEnumerator StartWin()
	{
		float startTime = Time.time;
		while (Time.time - startTime < 2.5f)
		{
			//Debug.Log(Time.time - startTime);
			if (IsWin() != true)
			{
				startWin = false;
				break;
			}
			yield return null;
		}
		if (startWin != false)
		{
			Win = true;
			Click = true;
		}
	}
	protected override void OnClick()
	{
		if (Win)
		{
			Click = false;
			Distroy = true;
			return;
		}
		base.OnClick();
	}
}
