
using System;
using UnityEngine;

/// <summary>
/// 配置方法
/// </summary>
public enum PlacementType
{
    Point,
    Line,
    Circle,
    Sphere
}


/// <summary>
/// 生成位置の分布方法
/// </summary>
public enum PlacementDistribution
{
    Even,   // 均等配置
    Random  // ランダム配置
}

/// <summary>
/// 円の軸
/// </summary>
public enum PlacementAxis
{
    X,
    Y,
    Z
}

[Serializable]
public class PlacementData
{
    [Header("基本設定")]
    public PlacementType placementType = PlacementType.Point;

    [Min(1)]
    public int count = 1;

    public PlacementDistribution distribution =
        PlacementDistribution.Even;

    [Header("共通設定")]
    public Vector3 offset = Vector3.zero;

    public Vector3 rotation = Vector3.zero;

    [Header("Line 設定")]
    public Vector3 lineStart = Vector3.zero;

    public Vector3 lineEnd = new Vector3(0, 0, 5);

    [Header("Circle 設定")]
    [Min(0)]
    public float circleRadius = 3f;

    public PlacementAxis circleAxis = PlacementAxis.Y;

    [Range(0f, 360f)]
    public float circleStartAngle = 0f;

    [Range(0f, 360f)]
    public float circleEndAngle = 360f;

    [Header("Sphere 設定")]
    [Min(0)]
    public float sphereRadius = 3f;

    [Range(0f, 180f)]
    public float spherePolarMin = 0f;

    [Range(0f, 180f)]
    public float spherePolarMax = 180f;

    [Range(0f, 360f)]
    public float sphereAzimuthStart = 0f;

    [Range(0f, 360f)]
    public float sphereAzimuthEnd = 360f;

    [Header("ランダム設定")]
    [Min(0f)]
    public float positionNoise = 0f;

    [Header("生成角度設定")]
    [Tooltip("配置形状に合わせて生成物の向きを変更する")]
    public bool affectGenerationAngle = false;
}
