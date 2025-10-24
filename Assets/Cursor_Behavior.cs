using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cursor_Behavior : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
		LastTime = -1000f;
		ClickParticles = GameObject.Find("Click_Particles");
	}
	public GameObject clickParticle;
	public GameObject ClickParticles;
	// Update is called once per frame

	public float ParticleGap = 0.5f;
	float LastTime = -1000f;
	public bool isMouse;
	bool NotOutSide()
	{
		if (this.transform.position.x < Main_Controller.ScreenMid.x ||
			this.transform.position.y < Main_Controller.ScreenMid.y ||
			this.transform.position.x > Main_Controller.ScreenRight.x ||
			this.transform.position.y > Main_Controller.ScreenRight.y
			) return false;
		return true;
	}
	void Update()
	{
		if (Main_Controller.MouseInput == false && isMouse) return;


		// 检测点是否在任意碰撞体内（按层级过滤）
		Collider2D hitCollider = null;
		if(NotOutSide())
			hitCollider = Physics2D.OverlapPoint(this.transform.position);

		if (hitCollider != null)
		{
			// 通知碰撞体作出反应
			hitCollider.GetComponent<Tuiocr>().Hit=true;
			Debug.Log("Click___  "+hitCollider.gameObject.name);
		}


		if (Time.time-LastTime>ParticleGap)
		{
			LastTime = Time.time;

			GameObject newParticle = Instantiate(clickParticle) as GameObject;
			newParticle.transform.position = this.transform.position;
			newParticle.transform.parent = ClickParticles.transform;
			newParticle.GetComponent<Time_Destroyer>().Father = this.gameObject;
		}
    }
}
