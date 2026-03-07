using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Audio_Manager : MonoBehaviour
{
	public AudioSource audioSource;
	public AudioClip click;
	public AudioClip board_appear;
	public AudioClip card;
	public AudioClip book_page;
	public AudioClip turn_circle;
	public AudioClip correct_card;
	public AudioClip complete_game;
	void Start()
	{
		if (audioSource == null)
			audioSource = GetComponent<AudioSource>();
	}

	public void PlaySoundClick()
	{
		audioSource.clip = click;
		audioSource.Play();
	}
	public void PlaySoundBoard()
	{
		audioSource.clip = board_appear;
		audioSource.Play();
	}
	public void PlaySoundCard()
	{
		audioSource.clip = card;
		audioSource.Play();
	}
	public void PlaySoundBook()
	{
		audioSource.clip = book_page;
		audioSource.Play();
	}
	public void PlaySoundTurncircle()
	{
		audioSource.clip = turn_circle;
		audioSource.Play();
	}
	public void PlaySoundCorrect()
	{
		audioSource.clip = correct_card;
		audioSource.Play();
	}
	public void PlaySoundComplete()
	{
		audioSource.clip = complete_game;
		audioSource.Play();
	}


	// Update is called once per frame
	void Update()
    {
        
    }
}
