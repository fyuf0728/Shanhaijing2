using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Broader_Line : MonoBehaviour
{
	public GameObject leftDown, upRight;
	//public Vector3 PosleftDown, PosupRight;
	public Vector3 RleftDown, RupRight;
	// Start is called before the first frame update
	void Start()
	{
}

    // Update is called once per frame
    void Update()
	{       //PosleftDown = leftDown.transform.position;
			//PosupRight = upRight.transform.position;
		RleftDown = leftDown.GetComponent<RectTransform>().localPosition;
		RupRight = upRight.GetComponent<RectTransform>().localPosition;
		this.GetComponent<LineRenderer>().SetPosition(0, RleftDown);
		this.GetComponent<LineRenderer>().SetPosition(1, new Vector3(RleftDown.x, RupRight.y, RleftDown.z));
		this.GetComponent<LineRenderer>().SetPosition(2, RupRight);
		this.GetComponent<LineRenderer>().SetPosition(3, new Vector3(RupRight.x, RleftDown.y, RleftDown.z));


	}
}
