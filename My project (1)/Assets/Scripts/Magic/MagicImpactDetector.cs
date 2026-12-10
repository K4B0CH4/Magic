using UnityEngine;

/// <summary>
/// 魔法の衝突を検知する
/// </summary>
public class MagicImpactDetector : MonoBehaviour
{
    private bool m_HasImpacted = false;

    /// <summary>
    /// 他のColliderと接触したとき
    /// </summary>
    private void OnTriggerEnter(Collider other)
    {
        if (m_HasImpacted || other == null)
        {
            return;
        }

        // 自分自身の子オブジェクトとの接触は無視
        if (other.transform == transform ||
            other.transform.IsChildOf(transform))
        {
            return;
        }

        m_HasImpacted = true;

        Debug.Log(
            $"魔法が衝突しました。対象：{other.name}",
            this
        );
    }
}