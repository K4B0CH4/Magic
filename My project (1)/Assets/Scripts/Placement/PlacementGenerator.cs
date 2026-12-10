
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 生成位置と生成角度
/// </summary>
public struct PlacementPoint
{
    public Vector3 Position;
    public Quaternion Rotation;

    public PlacementPoint(Vector3 position, Quaternion rotation)
    {
        Position = position;
        Rotation = rotation;
    }
}

/// <summary>
/// 配置座標・角度生成クラス
/// </summary>
public static class PlacementGenerator
{
    // 従来の座標だけを取得する機能も残す
    public static List<Vector3> Generate(
        PlacementData data,
        Transform origin = null)
    {
        List<Vector3> positions = new List<Vector3>();

        List<PlacementPoint> points =
            GenerateDetailed(data, origin);

        foreach (PlacementPoint point in points)
        {
            positions.Add(point.Position);
        }

        return positions;
    }

    /// <summary>
    /// 座標と回転情報を生成する
    /// </summary>
    public static List<PlacementPoint> GenerateDetailed(
        PlacementData data,
        Transform origin = null)
    {
        List<PlacementPoint> results =
            new List<PlacementPoint>();

        if (data == null)
        {
            return results;
        }

        int count = Mathf.Max(1, data.count);

        Quaternion placementRotation =
            Quaternion.Euler(data.rotation);

        Quaternion originRotation = origin != null
            ? origin.rotation
            : Quaternion.identity;

        for (int i = 0; i < count; i++)
        {
            Vector3 localPosition = Vector3.zero;

            // 配置形状による回転
            Quaternion shapeRotation = Quaternion.identity;

            switch (data.placementType)
            {
                // Point
                case PlacementType.Point:
                    localPosition = Vector3.zero;
                    break;

                // Line
                case PlacementType.Line:
                    localPosition = GenerateLine(
                        data, i, count);

                    if (data.affectGenerationAngle)
                    {
                        Vector3 direction =
                            data.lineEnd - data.lineStart;

                        if (direction.sqrMagnitude > 0.0001f)
                        {
                            // パーティクルのX方向を線の方向へ向ける
                            shapeRotation =
                                Quaternion.FromToRotation(
                                    Vector3.right,
                                    direction.normalized
                                );
                        }
                    }
                    break;

                // Circle
                case PlacementType.Circle:
                    float circleAngle;

                    localPosition = GenerateCircle(
                        data, i, count, out circleAngle);

                    if (data.affectGenerationAngle)
                    {
                        shapeRotation =
                            GenerateCircleRotation(
                                data, circleAngle);
                    }
                    break;

                // Sphere
                case PlacementType.Sphere:
                    Vector3 sphereNormal;

                    localPosition = GenerateSphere(
                        data, i, count, out sphereNormal);

                    if (data.affectGenerationAngle)
                    {
                        // パーティクルのY方向を球面の法線へ向ける
                        shapeRotation =
                            Quaternion.FromToRotation(
                                Vector3.up,
                                sphereNormal
                            );
                    }
                    break;
            }

            // 共通オフセット
            localPosition += data.offset;

            // 位置ノイズ
            if (data.positionNoise > 0f)
            {
                localPosition += new Vector3(
                    Random.Range(
                        -data.positionNoise,
                        data.positionNoise),

                    Random.Range(
                        -data.positionNoise,
                        data.positionNoise),

                    Random.Range(
                        -data.positionNoise,
                        data.positionNoise)
                );
            }

            // 配置全体の回転
            localPosition =
                placementRotation * localPosition;

            // ワールド座標へ変換
            Vector3 worldPosition = origin != null
                ? origin.TransformPoint(localPosition)
                : localPosition;

            // 生成角度を決定
            Quaternion worldRotation =
                originRotation *
                placementRotation *
                shapeRotation;

            results.Add(
                new PlacementPoint(
                    worldPosition,
                    worldRotation
                )
            );
        }

        return results;
    }

    // =====================================
    // Line
    // =====================================

    private static Vector3 GenerateLine(
        PlacementData data,
        int index,
        int count)
    {
        float t;

        if (data.distribution ==
            PlacementDistribution.Random)
        {
            t = Random.value;
        }
        else
        {
            t = count == 1
                ? 0.5f
                : (float)index / (count - 1);
        }

        return Vector3.Lerp(
            data.lineStart,
            data.lineEnd,
            t
        );
    }

    // =====================================
    // Circle
    // =====================================

    private static Vector3 GenerateCircle(
        PlacementData data,
        int index,
        int count,
        out float angle)
    {
        if (data.distribution ==
            PlacementDistribution.Random)
        {
            angle = Random.Range(
                data.circleStartAngle,
                data.circleEndAngle
            );
        }
        else
        {
            float t = count == 1
                ? 0.5f
                : (float)index / count;

            angle = Mathf.Lerp(
                data.circleStartAngle,
                data.circleEndAngle,
                t
            );
        }

        float radian = angle * Mathf.Deg2Rad;

        float x = Mathf.Cos(radian) *
                  data.circleRadius;

        float y = Mathf.Sin(radian) *
                  data.circleRadius;

        switch (data.circleAxis)
        {
            case PlacementAxis.X:
                return new Vector3(0f, x, y);

            case PlacementAxis.Y:
                return new Vector3(x, 0f, y);

            case PlacementAxis.Z:
                return new Vector3(x, y, 0f);
        }

        return Vector3.zero;
    }

    /// <summary>
    /// Circleの生成角度を決定
    /// </summary>
    private static Quaternion GenerateCircleRotation(
        PlacementData data,
        float angle)
    {
        float radian = angle * Mathf.Deg2Rad;

        float cos = Mathf.Cos(radian);
        float sin = Mathf.Sin(radian);

        Vector3 upDirection = Vector3.up;

        switch (data.circleAxis)
        {
            case PlacementAxis.X:
                // 円弧の方向
                upDirection = new Vector3(
                    0f, -sin, cos);
                break;

            case PlacementAxis.Y:
                // 円の中心から外側へ向ける
                upDirection = new Vector3(
                    cos,0f,sin
                );
                break;
            case PlacementAxis.Z:
                // 円の外周方向
                upDirection = new Vector3(
                    cos, sin, 0f);
                break;
        }

        return Quaternion.FromToRotation(
            Vector3.up,
            upDirection.normalized
        );
    }

    // =====================================
    // Sphere
    // =====================================

    private static Vector3 GenerateSphere(
        PlacementData data,
        int index,
        int count,
        out Vector3 normal)
    {
        float polar;
        float azimuth;

        float minPolar = Mathf.Min(
            data.spherePolarMin,
            data.spherePolarMax
        );

        float maxPolar = Mathf.Max(
            data.spherePolarMin,
            data.spherePolarMax
        );

        if (data.distribution ==
            PlacementDistribution.Random)
        {
            // 球面上の面積に偏りにくいランダム配置
            float minCos =
                Mathf.Cos(maxPolar * Mathf.Deg2Rad);

            float maxCos =
                Mathf.Cos(minPolar * Mathf.Deg2Rad);

            float cosTheta =
                Random.Range(minCos, maxCos);

            polar = Mathf.Acos(
                Mathf.Clamp(cosTheta, -1f, 1f)
            ) * Mathf.Rad2Deg;

            azimuth = Random.Range(
                data.sphereAzimuthStart,
                data.sphereAzimuthEnd
            );
        }
        else
        {
            float t = (index + 0.5f) / count;

            float minCos =
                Mathf.Cos(maxPolar * Mathf.Deg2Rad);

            float maxCos =
                Mathf.Cos(minPolar * Mathf.Deg2Rad);

            float cosTheta = Mathf.Lerp(
                maxCos,
                minCos,
                t
            );

            polar = Mathf.Acos(
                Mathf.Clamp(cosTheta, -1f, 1f)
            ) * Mathf.Rad2Deg;

            float range = Mathf.Max(
                0f,
                data.sphereAzimuthEnd -
                data.sphereAzimuthStart
            );

            float goldenAngle = 137.507764f;

            azimuth = range > 0.0001f
                ? data.sphereAzimuthStart +
                  Mathf.Repeat(
                      index * goldenAngle,
                      range)
                : data.sphereAzimuthStart;
        }

        float polarRad = polar * Mathf.Deg2Rad;
        float azimuthRad = azimuth * Mathf.Deg2Rad;

        normal = new Vector3(
            Mathf.Sin(polarRad) *
            Mathf.Cos(azimuthRad),

            Mathf.Cos(polarRad),

            Mathf.Sin(polarRad) *
            Mathf.Sin(azimuthRad)
        ).normalized;

        return normal * data.sphereRadius;
    }
}
