using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Time_Destroyer : MonoBehaviour
{
	// Start is called before the first frame update
	public float DurationTime = 0.2f;
	float startTime;
	public GameObject Father;
	public GameObject Child;
    void Start()
    {
		startTime = Time.time;
		shapeModule = this.GetComponent<ParticleSystem>().shape;
	}

	// Update is called once per frame
	private ParticleSystem.ShapeModule shapeModule;
	void Update()
    {
		if (Father != null)
		{
			shapeModule.position= Father.GetComponent<Cursor_Behavior>().CalPos - this.transform.position; //Father.transform.position -this.transform.position;
			Child.transform.position = Father.GetComponent<Cursor_Behavior>().CalPos; // Father.transform.position;
		}
        if(Time.time-startTime>DurationTime)
		{
			Destroy(this.gameObject);
		}
    }
}
