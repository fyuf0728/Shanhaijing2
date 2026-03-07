using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DirectLine : MonoBehaviour
{
	[Header("路径参数（XoY平面）")]
	[Tooltip("相对于当前物体的起点（本地坐标，Z强制为0）")]
	public Vector2 localPathStart = new Vector2(-10, 0);
	[Tooltip("相对于当前物体的终点（本地坐标，Z强制为0）")]
	public Vector2 localPathEnd = new Vector2(10, 0);

	[Header("车流生成参数")]
	[Tooltip("车流单元母本（必须赋值！）")]
	public GameObject ParticlePrefab;
	[Tooltip("生成车流单元的间隔（秒）")]
	public float spawnInterval = 1f;
	[Tooltip("车流单元移动速度（单位/秒）")]
	public float moveSpeed = 5f;
	[Tooltip("生成时的随机偏移（避免完全对齐）")]
	public float randomOffset = 0.5f;

	private LineRenderer _lineRenderer;
	private Coroutine _spawnCoroutine; // 生成协程，用于暂停/恢复
	private Vector3 _worldPathStart;   // 路径起点（世界坐标）
	private Vector3 _worldPathEnd;     // 路径终点（世界坐标）

	void Awake()
	{
		// 校验母本是否赋值
		if (ParticlePrefab == null)
		{
			Debug.LogError("请为ParticlePrefab赋值车流母本！", this);
			enabled = false;
			return;
		}
	}

	GameObject RoadParticles;
	void Start()
	{
		RoadParticles = GameObject.Find("Road_Particles");
	}

	public bool TurnOn,TurnOff;

	void Update()
	{
		UpdatePathWorldPosition();
		if (TurnOn)
		{
			ToggleTraffic(true);
			TurnOn = TurnOff = false;
		}
		else if (TurnOff)
		{
			ToggleTraffic(false);
			TurnOff = false;
		}
	}

	/// <summary>
	/// 更新路径的世界坐标（XoY平面，Z=0）
	/// </summary>
	void UpdatePathWorldPosition()
	{
		_worldPathStart = transform.TransformPoint(new Vector3(localPathStart.x, localPathStart.y, 0));
		_worldPathEnd = transform.TransformPoint(new Vector3(localPathEnd.x, localPathEnd.y, 0));
	}

	/// <summary>
	/// 循环生成车流单元的协程
	/// </summary>
	IEnumerator SpawnParticlesCoroutine()
	{
		while (enabled)
		{
			// 生成单个车流单元
			SpawnSingleParticle();

			// 等待指定间隔后生成下一个
			yield return new WaitForSeconds(spawnInterval);
		}
	}

	/// <summary>
	/// 生成单个车流单元并启动移动逻辑
	/// </summary>
	void SpawnSingleParticle()
	{
		// 1. 计算生成位置（起点 + 随机偏移，限制XoY平面）
		Vector3 spawnPos = _worldPathStart + new Vector3(
			Random.Range(-randomOffset, randomOffset),
			Random.Range(-randomOffset, randomOffset),
			0
		);

		// 2. 生成母本复制体
		GameObject particle = Instantiate(
			ParticlePrefab,
			spawnPos,
			Quaternion.identity // 可根据路径方向旋转：Quaternion.LookRotation(_worldPathEnd - _worldPathStart)
		);
		particle.transform.parent = RoadParticles.transform;

		// 3. 启动移动协程
		StartCoroutine(MoveParticleToEndCoroutine(particle));
	}

	/// <summary>
	/// 控制车流单元从起点移动到终点，到达后销毁
	/// </summary>
	IEnumerator MoveParticleToEndCoroutine(GameObject particle)
	{
		if (particle == null) yield break;

		Transform particleTrans = particle.transform;
		float totalDistance = Vector3.Distance(_worldPathStart, _worldPathEnd);
		float moveTime = totalDistance / moveSpeed; // 总移动时间
		float elapsedTime = 0f;

		while (elapsedTime < moveTime && particle != null)
		{
			// 线性插值移动（匀速）
			float t = elapsedTime / moveTime;
			particleTrans.position = Vector3.Lerp(_worldPathStart, _worldPathEnd, t);

			elapsedTime += Time.deltaTime;
			yield return null;
		}

		// 到达终点/物体被销毁时，清理复制体
		if (particle != null)
			Destroy(particle);
	}

	/// <summary>
	/// 暂停/恢复车流生成（外部调用接口）
	/// </summary>
	public void ToggleTraffic(bool isStart)
	{
		if (isStart && _spawnCoroutine == null)
		{
			_spawnCoroutine = StartCoroutine(SpawnParticlesCoroutine());
		}
		else if (!isStart && _spawnCoroutine != null)
		{
			StopCoroutine(_spawnCoroutine);
			_spawnCoroutine = null;
		}
	}
#if UNITY_EDITOR
	// 编辑器预览路径
	void OnDrawGizmos()
	{
		if (!Application.isPlaying)
		{
			Vector3 previewStart = transform.TransformPoint(new Vector3(localPathStart.x, localPathStart.y, 0));
			Vector3 previewEnd = transform.TransformPoint(new Vector3(localPathEnd.x, localPathEnd.y, 0));
			Gizmos.color = Color.white;
			Gizmos.DrawLine(previewStart, previewEnd);
			Gizmos.DrawSphere(previewStart, 0.2f);
			Gizmos.color = Color.yellow;
			Gizmos.DrawSphere(previewEnd, 0.2f);
		}
	}
#endif
	// 销毁时停止协程，避免内存泄漏
	void OnDestroy()
	{
		if (_spawnCoroutine != null)
			StopCoroutine(_spawnCoroutine);
	}
}