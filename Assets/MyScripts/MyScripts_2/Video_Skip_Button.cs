using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class Video_Skip_Button : Trigger_Button_Base
{
	public Video_Board[] VideoB;
	protected override void OnDistroy()
	{
		base.OnDistroy();
		if (VideoB != null)
		{
			foreach(Video_Board video in VideoB)
			{
				video.EndVideo();
			}
		}
	}
}
