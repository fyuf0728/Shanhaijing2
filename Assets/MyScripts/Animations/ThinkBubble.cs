using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[SelectionBase]
[RequireComponent(typeof(LineRenderer))]
public class ThinkBubble : MonoBehaviour
{
	[Header("椭圆基础参数")]
	[Tooltip("椭圆长半轴（X方向）")]
	public float ellipseRadiusX = 20f;
	[Tooltip("椭圆短半轴（Y方向）")]
	public float ellipseRadiusY = 10f;

	[Header("波动参数")]
	[Tooltip("波动幅度（径向偏移最大值）")]
	public float waveAmplitude = 0.3f;
	[Tooltip("波动频率（角度方向的周期数）")]
	public float waveFrequency = 8f;
	[Tooltip("波动速度（时间流逝速率）")]
	public float waveSpeed = 1f;

	[Header("渲染参数")]
	[Tooltip("轮廓顶点数量（越多越平滑）")]
	public int vertexCount = 50;
	[Tooltip("线条宽度")]
	public float lineWidth = 0.5f;

	private LineRenderer _lineRenderer;
	private Vector3[] _bubbleVertices; // 存储计算后的顶点
	private Vector3 World_Scale;

	void Awake()
	{
		// 获取并初始化LineRenderer
		_lineRenderer = GetComponent<LineRenderer>();
		_lineRenderer.positionCount = vertexCount; // 设置顶点数量
		_lineRenderer.loop = true; // 闭合轮廓
		_lineRenderer.widthMultiplier = lineWidth;
		_lineRenderer.material = new Material(Shader.Find("Sprites/Default")); // 基础材质

		_bubbleVertices = new Vector3[vertexCount];

		World_Scale = GetWorldScale();
	}

	void Update()
	{
		UpdateBubbleVertices();
		_lineRenderer.SetPositions(_bubbleVertices); // 赋值给LineRenderer
	}
	public Vector3 GetWorldScale()
	{
		Vector3 worldScale = transform.localScale;
		Transform parent = transform.parent;

		// 递归遍历所有父物体，累积缩放
		while (parent != null)
		{
			worldScale = Vector3.Scale(worldScale, parent.localScale);
			parent = parent.parent;
		}

		return worldScale;
	}
	/// <summary>
	/// 计算每个顶点的位置（椭圆+径向正弦波动）
	/// </summary>
	void UpdateBubbleVertices()
	{
		float time = Time.time * waveSpeed; // 时间驱动波动
		float angleStep = 2 * Mathf.PI / vertexCount; // 每个顶点的角度步长

		for (int i = 0; i < vertexCount; i++)
		{
			// 1. 基础角度（0~2π）
			float angle = i * angleStep;

			// 2. 计算椭圆基础位置（无波动时的位置）
			float baseX = ellipseRadiusX * World_Scale.x * Mathf.Cos(angle);
			float baseY = ellipseRadiusY * World_Scale.y * Mathf.Sin(angle);
			Vector2 basePos = new Vector2(baseX, baseY);

			// 3. 计算径向波动偏移：随角度和时间变化的正弦值
			// sin(angle * 频率 + 时间) 让波动沿角度方向周期性分布，且随时间移动
			float waveOffset = waveAmplitude * Mathf.Sin(angle * waveFrequency + time);

			// 4. 归一化径向方向（从中心指向基础顶点），叠加波动偏移
			Vector2 radialDir = basePos.normalized; // 径向单位向量
			Vector2 finalPos = basePos + radialDir * waveOffset;

			// 5. 赋值给顶点数组（Z轴为0，2D场景）
			_bubbleVertices[i] = new Vector3(this.transform.position.x+finalPos.x, this.transform.position.y+finalPos.y, 0);
		}
	}
}
