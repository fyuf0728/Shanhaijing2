using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Show_Mesh : MonoBehaviour
{
#if UNITY_EDITOR
	public Mesh mesh; // 要绘制的网格
	void OnDrawGizmos()
	{
		Gizmos.color = Color.white;
		Gizmos.DrawMesh(mesh, this.transform.position, this.transform.rotation, this.transform.localScale);
	}
#endif
}
