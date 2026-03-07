using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Set_Display : MonoBehaviour
{
	public string[] Text = new string[5];

	public static int MyScreenWidth = 1542, MyScreenHeight = 753;

	IEnumerator Start()
	{
		// 1. 初始化主显示器（Display 0）
		int mainWidth = 1920;// 1542;//1285
		int mainHeight = 1080;// 753;//628
		//Display.displays[0].Activate(mainWidth, mainHeight, 60); // 为Display 0指定分辨率
		Screen.SetResolution(mainWidth, mainHeight, FullScreenMode.Windowed); // 主窗口用窗口模式
		Text[0] = $"主显示器激活：{mainWidth}x{mainHeight}";

		// 2. 检测并初始化第二显示器（Display 1）
		float timeout = 5f;
		float elapsed = 0;
		bool secondDisplayReady = false;

		while (elapsed < timeout)
		{
			if (Display.displays.Length > 1)
			{
				// 检查第二显示器是否可用
				if (Display.displays[1].systemWidth > 0)
				{
					secondDisplayReady = true;
					break;
				}
			}
			elapsed += Time.deltaTime;
			yield return null;
		}

		if (secondDisplayReady)
		{
			// 3. 为第二显示器指定独立分辨率（示例：1920x1080）
			int secondWidth = Display.displays[1].systemWidth;
			int secondHeight = Display.displays[1].systemHeight;
			//display.Activate(secondWidth, secondHeight, 60); // 关键：单独设置分辨率

			Display.displays[1].Activate();

			Text[1] = $"第二显示器激活：{secondWidth}x{secondHeight}";
		}
		else
		{
			Text[3] = "未检测到第二显示器";
		}
	}
	/*
	IEnumerator Start()
	{
			yield return null;
		// 1. 初始化主显示器（Display 0）
		int mainWidth = 1285;
		int mainHeight = 628;
		Display.displays[1].Activate(mainWidth, mainHeight, 60); // 为Display 0指定分辨率
		Screen.SetResolution(3840, 2160, FullScreenMode.MaximizedWindow); // 主窗口用窗口模式
		//Text[0] = $"主显示器激活：{mainWidth}x{mainHeight}";

		//// 2. 检测并初始化第二显示器（Display 1）
		//float timeout = 5f;
		//float elapsed = 0;
		//bool secondDisplayReady = false;

		//while (elapsed < timeout)
		//{
		//	if (Display.displays.Length > 1)
		//	{
		//		// 检查第二显示器是否可用
		//		if (Display.displays[1].systemWidth > 0)
		//		{
		//			secondDisplayReady = true;
		//			break;
		//		}
		//	}
		//	elapsed += Time.deltaTime;
		//}

		//if (secondDisplayReady)
		//{
		// 3. 为第二显示器指定独立分辨率（示例：1920x1080）
			Display.displays[0].Activate(3840, 2160, 60); // 关键：单独设置分辨率
			//Text[1] = $"第二显示器激活：{secondWidth}x{secondHeight}";
		//}
		//else
		//{
		//	Text[3] = "未检测到第二显示器";
		//}
	}
	*/
}

/*
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Set_Display : MonoBehaviour
{
	public string[] Text = new string[5];
	IEnumerator Start()
	{
		// 轮询检测显示器
		float timeout = 5f;
		float elapsed = 0;
		bool secondDisplayReady = false;

		while (elapsed < timeout)
		{
			Text[0] = ($"检测显示器...数量：{Display.displays.Length}");
			Text[1] = ($"第一显示器已激活：分辨率 {Display.displays[0].systemWidth}x{Display.displays[0].systemHeight}");

			if (Display.displays.Length > 1)
			{
				// 检查显示器是否已激活且分辨率有效
				if (Display.displays[1].systemWidth > 0 && Display.displays[1].systemHeight > 0)
				{
					secondDisplayReady = true;
					break;
				}
			}

			elapsed += Time.deltaTime;
			yield return null;
		}

		// 配置第二显示器
		if (secondDisplayReady)
		{
			// 1. 激活显示器
			Display.displays[1].Activate();

			// 2. 设置主摄像机输出到第二显示器（关键！）
			Camera.main.targetDisplay = 1;

			// 3. 设置分辨率（可选）
			Screen.SetResolution(
				Display.displays[1].systemWidth,
				Display.displays[1].systemHeight,
				FullScreenMode.FullScreenWindow
			);

			Text[2] = ($"第二显示器已激活：分辨率 {Display.displays[1].systemWidth}x{Display.displays[1].systemHeight}");
		}
		else
		{
			Text[3]= ("未检测到第二显示器，使用默认单屏");
		}
	}
}
*/