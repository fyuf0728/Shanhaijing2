using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class Video_Board : Trigger_Button_Base
{
	public GameObject videoPlane;
	private VideoPlayer _videoPlayer;
	public VideoPlayer _videoPlayer1;
	public VideoPlayer _videoPlayer2;

	public Trigger_Starter next_starter;
	public AudioSource BGM;
	public Trigger_Button_Base Button_Skip;
	void Awake()
	{
		_videoPlayer = videoPlane.GetComponent<VideoPlayer>();
		_videoPlayer.loopPointReached += OnVideoLoopPointReached; // 监听播放完毕
	}
	protected override void OnClick()
	{
		//base.OnClick();
		if (videoPlane != null)
		{
			//Debug.Log("视频开始！");
			videoPlane.SetActive(true);
			videoPlane.GetComponent<VideoPlayer>().Play();
		}
	}
	bool hasEnd = false;
	public void EndVideo()
	{
		if (hasEnd == true) return;
		hasEnd = true;
		Debug.Log("视频播放完毕！");
		if(Button_Skip!=null)
		{
			Button_Skip.Distroy = true;
		}
		videoPlane.SetActive(false);
		if (next_starter != null)
			next_starter.Distroy = true;
		if (BGM != null)
			BGM.Play();
		videoPlane.GetComponent<VideoPlayer>().Stop();
		if (_videoPlayer1 != null)
		{
			_videoPlayer1.Stop();
			_videoPlayer1.gameObject.SetActive(false);
		}
		if (_videoPlayer2 != null)
		{
			_videoPlayer2.Stop();
			_videoPlayer2.gameObject.SetActive(false);
		}
	}
	void OnVideoLoopPointReached(VideoPlayer vp)
	{
		EndVideo();
	}

	protected override void OnDistroy()
	{
		base.OnDistroy();
	}
}
