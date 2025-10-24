using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Send_Message_Button : Trigger_Multy_Button_Base
{
	[SerializeField]
	private Message_Receiver receiver;
	public int ID;


	protected override void OnDistroy()
	{
		base.OnDistroy();
		Send_Message_Button b = this;
		receiver.Receive_Message(ID,b);
	}
}
