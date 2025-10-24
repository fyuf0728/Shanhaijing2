using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class resizable_Image_behavior : MonoBehaviour
{
	public Transform targetObject;  // 场景中的3D物体
	public RectTransform uiImage;   // UI图片的RectTransform
	public RectTransform sonImage;   // UI图片的RectTransform
	public Camera mainCamera;      // 渲染场景的相机
	Vector2 OriSonScale; Vector3 screenPos;
	float OriFontSizeScale;
	public bool followTargetObject = false;
	private void Start()
	{
		if (sonImage != null)
		{
			OriSonScale = new Vector2(sonImage.sizeDelta.x / uiImage.sizeDelta.x, sonImage.sizeDelta.y / uiImage.sizeDelta.y);
			OriFontSizeScale = sonImage.GetComponent<TMP_Text>().fontSize / uiImage.sizeDelta.y;
		}
	}
	void Update()
	{
		mainCamera = Camera.main;

	

		if(followTargetObject==true)
			// 将3D物体的世界坐标转换为屏幕坐标
			screenPos = mainCamera.WorldToScreenPoint(targetObject.position);
		else{
			// 获取画布尺寸
			Vector2 canvasSize = GetComponentInParent<Canvas>().GetComponent<RectTransform>().sizeDelta;

			// 设置位置到中心
			screenPos = new Vector2(canvasSize.x * 0.5f,canvasSize.y * 0.5f);
		}

		// 设置UI图片的位置
		uiImage.position = screenPos;

		// 计算并同步大小（基于物体在屏幕上的尺寸）
		Vector3 objectSize = targetObject.lossyScale;
		Vector3 screenSize = mainCamera.WorldToScreenPoint(objectSize) -
						   mainCamera.WorldToScreenPoint(Vector3.zero);
		uiImage.sizeDelta = new Vector2(screenSize.x*5, screenSize.y*5);
		if(sonImage!=null)
		{
			sonImage.sizeDelta = new Vector2(OriSonScale.x* uiImage.sizeDelta.x, OriSonScale.y * uiImage.sizeDelta.y);
			sonImage.GetComponent<TMP_Text>().fontSize= OriFontSizeScale*uiImage.sizeDelta.y;
		}

	}
}
