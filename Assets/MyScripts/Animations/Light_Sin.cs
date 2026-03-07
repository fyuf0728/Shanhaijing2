using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Light_Sin : MonoBehaviour
{
	// Start is called before the first frame update
	Light2D l;
	float ori;
	public float mul=4f;
	void Start()
    {
		l = this.GetComponent<Light2D>();
		ori = l.intensity;
    }

    // Update is called once per frame
    void Update()
    {
		l.intensity = Mathf.Sin(Time.time * mul) * ori * 0.5f + ori;
    }
}
