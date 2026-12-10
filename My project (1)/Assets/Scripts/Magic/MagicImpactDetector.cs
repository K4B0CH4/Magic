using System;
using UnityEngine;

/// <summary>
/// 魔法の衝突を検知する
/// </summary>
public class MagicImpactDetector : MonoBehaviour
{
    private bool m_HasImpacted = false;

    // 衝突位置と衝突面の向きを通知
    public event Action<Vector3, Vector3> OnImpact;

    private void OnTriggerEnter(Collider other)
    {
        if (m_HasImpacted || other == null)
        {
            return;
        }

        if (other.transform == transform ||
            other.transform.IsChildOf(transform))
        {
            return;
        }

        m_HasImpacted = true;

        // 衝突位置を取得
        Vector3 impactPoint =
            other.ClosestPoint(transform.position);

        // 衝突面の向きを取得
        Vector3 impactNormal =
            (transform.position - impactPoint).normalized;

        if (impactNormal.sqrMagnitude < 0.0001f)
        {
            impactNormal = -transform.forward;
        }

        Debug.Log(
            $"魔法が衝突しました。対象：{other.name}",
            this
        );

        // 衝突情報を外部へ通知
        OnImpact?.Invoke(impactPoint, impactNormal);
    }
}