using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Light_Random : MonoBehaviour
{
	// Start is called before the first frame update
	Light2D mylight;
	public float maxIntensity = 0;
	public bool isFather = true;
	void Start()
	{
		mylight = this.GetComponent<Light2D>();
		if (maxIntensity == 0) maxIntensity = mylight.intensity;
	}

	// Update is called once per frame
	int T = 0;
	public float nowmylight;
	public bool Off = false;
	void Update()
	{
		T++;
		if (T % 20 == 1)
		{
			if (isFather == true)
			{
				nowmylight = Random.Range(maxIntensity / 2, maxIntensity);

				foreach (Transform lchild in this.transform)
				{
					if (lchild.GetComponent<Light_Random>())
					{
						Light_Random mylightchild = lchild.GetComponent<Light_Random>();
						mylightchild.nowmylight = nowmylight / maxIntensity * mylightchild.maxIntensity;
					}
				}
			}
		}
		if (Off == true)
		{
			nowmylight = 0;
			mylight.intensity = Mathf.Lerp(mylight.intensity, nowmylight, 0.5f);
		}

		mylight.intensity = Mathf.Lerp(mylight.intensity, nowmylight, 0.1f);
	}
}