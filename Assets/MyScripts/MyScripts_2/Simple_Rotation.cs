using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;

public class Simple_Rotation : MonoBehaviour
{
    public float speed = 20f;
    void Update()
    {
        this.transform.localEulerAngles += new Vector3(0,0,speed * Time.deltaTime);
        
    }
}
