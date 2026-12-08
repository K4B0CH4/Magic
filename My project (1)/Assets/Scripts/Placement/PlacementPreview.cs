
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Sceneビューに配置位置を表示する
/// </summary>
public class PlacementPreview : MonoBehaviour
{
    [Header("配置設定")]
    [SerializeField]
    private PlacementData m_PlacementData = new PlacementData();

    [SerializeField]
    private bool m_ShowOrientation = true;

    [SerializeField]
    private float m_AxisLength = 0.5f;
    [Header("表示設定")]
    [SerializeField]
    private float m_PointSize = 0.15f;

    [SerializeField]
    private bool m_ShowConnections = true;

    [Header("ランダム設定")]
    [SerializeField]
    private int m_RandomSeed = 12345;

    /// <summary>
    /// Sceneビュー描画
    /// </summary>
    private void OnDrawGizmos()
    {
        if (m_PlacementData == null)
        {
            return;
        }

        List<PlacementPoint> points =
            PlacementGenerator.GenerateDetailed(
                m_PlacementData,
                transform
            );

        List<Vector3> positions = new List<Vector3>();

        foreach (PlacementPoint point in points)
        {
            positions.Add(point.Position);

            Gizmos.color = Color.cyan;
            Gizmos.DrawSphere(
                point.Position,
                m_PointSize
            );

            if (m_ShowOrientation)
            {
                // X方向
                Gizmos.color = Color.red;
                Gizmos.DrawLine(
                    point.Position,
                    point.Position +
                    point.Rotation * Vector3.right * m_AxisLength
                );

                // Y方向
                Gizmos.color = Color.green;
                Gizmos.DrawLine(
                    point.Position,
                    point.Position +
                    point.Rotation * Vector3.up * m_AxisLength
                );

                // Z方向
                Gizmos.color = Color.blue;
                Gizmos.DrawLine(
                    point.Position,
                    point.Position +
                    point.Rotation * Vector3.forward * m_AxisLength
                );
            }
        }
    }
}
