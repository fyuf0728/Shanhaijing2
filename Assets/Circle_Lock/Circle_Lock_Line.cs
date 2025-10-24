using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Circle_Lock_Line : MonoBehaviour
{
    // Start is called before the first frame update

    public Circle_Lock Cir1;
    public int Pos1;
    public Circle_Lock Cir2;
    public int Pos2;
    public bool On;
    public Color OnColor;
    public Color OffColor;

    void Start()
    {
        foreach(Transform child in this.transform)
        {
            if(child.GetComponent<SpriteRenderer>())
                child.GetComponent<SpriteRenderer>().color = OffColor;
        }
        On = false;
		foreach (Transform child in this.transform)
		{
			if (child.GetComponent<Light2D>())
				child.GetComponent<Light2D>().enabled = false;
		}
	}

    // Update is called once per frame
    void Update()
    {
        if (Cir1.MyColor[Pos1 - 1] ==
            Cir2.MyColor[Pos2 - 1] && On == false)
        {
            foreach (Transform child in this.transform)
            {
                if (child.GetComponent<Light2D>())
                    child.GetComponent<Light2D>().enabled = true;
            }
            On = true;
        }
        else if (Cir1.MyColor[Pos1 - 1] !=
            Cir2.MyColor[Pos2 - 1] && On == true)
		{
			foreach (Transform child in this.transform)
			{
				if (child.GetComponent<Light2D>())
					child.GetComponent<Light2D>().enabled = false;
			}
			On = false;
        }

    }
}
