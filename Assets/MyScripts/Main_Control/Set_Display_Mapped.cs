using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Set_Display_Mapped : MonoBehaviour
{
	// Start is called before the first frame update

	KeyCode[] hotKey = { KeyCode.Alpha1, KeyCode.Alpha2, KeyCode.Alpha3,
	KeyCode.Alpha4, KeyCode.Alpha5, KeyCode.Alpha6, KeyCode.Alpha7,
	KeyCode.Alpha8, KeyCode.Alpha9, KeyCode.Alpha0, KeyCode.T,
	KeyCode.Y, KeyCode.U, KeyCode.I, KeyCode.O, KeyCode.P, KeyCode.K, KeyCode.L};

	public GameObject[] boarder = new GameObject[18];

	public int status;
	public bool hasStatus;

	void Start()
    {
		hasStatus = false;

	}

    // Update is called once per frame
    void Update()
    {
		for(int i=0;i<hotKey.Length;i++)
		{
			if (Input.GetKeyDown(hotKey[i]))
			{
				hasStatus = true;
				status = i;
			}
		}
		if (Input.GetKeyDown(KeyCode.Q))
		{
			hasStatus = false;
		}
		if (Input.GetKeyDown(KeyCode.M))
		{
			boarder[18].SetActive(true);
			boarder[19].SetActive(true);
		}
		if (Input.GetKeyDown(KeyCode.N))
		{
			boarder[18].SetActive(false);
			boarder[19].SetActive(false);
		}

		if (hasStatus)
		{
			GameObject now = boarder[status];
			Vector3 p = now.GetComponent<RectTransform>().localPosition;
			int ax = 0, ay = 0;
			if (Input.GetKeyDown(KeyCode.A))
			{
				ax = -1; ay = 0;
			}
			if (Input.GetKeyDown(KeyCode.W))
			{
				ax = 0; ay = 1;
			}
			if (Input.GetKeyDown(KeyCode.S))
			{
				ax = 0; ay = -1;
			}
			if (Input.GetKeyDown(KeyCode.D))
			{
				ax = 1; ay = 0;
			}

			if (Input.GetKeyDown(KeyCode.LeftArrow))
			{
				ax = -10; ay = 0;
			}
			if (Input.GetKeyDown(KeyCode.UpArrow))
			{
				ax = 0; ay = 10;
			}
			if (Input.GetKeyDown(KeyCode.DownArrow))
			{
				ax = 0; ay = -10;
			}
			if (Input.GetKeyDown(KeyCode.RightArrow))
			{
				ax = 10; ay = 0;
			}
			now.GetComponent<RectTransform>().localPosition = new Vector3(p.x+ax, p.y+ay, p.z);
		}

	}
}
