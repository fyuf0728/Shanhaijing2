using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Simple_Text_Behavior : MonoBehaviour
{
	private TextMeshProUGUI text;
	void Start()
    {
		text = GetComponent<TextMeshProUGUI>();
	}
	public Set_Display sd;
    void Update()
	{
		text.text = "";
		foreach (string t in sd.Text)
		{
			if(t!=null && t!= ""){
				text.text += t+'\n';
			}
		}
	}
}
