using UnityEngine;

/// <summary>
/// Playerから魔法の選択・詠唱・発動を管理する
/// </summary>
public class PlayerMagicController : MonoBehaviour
{
    [Header("魔法制御")]
    [SerializeField]
    private MagicController m_MagicController;

    // 詠唱中かどうか
    private bool m_IsChanting = false;

    private void Awake()
    {
        if (m_MagicController == null)
        {
            Debug.LogError(
                "MagicControllerが設定されていません。"
            );
        }
    }

    private void Update()
    {
        if (m_MagicController == null)
        {
            return;
        }

        // 数字キーでランクを選択して詠唱開始
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            m_MagicController.PlayMagicCircle(Magic.MagicRank.Rank1);
            m_IsChanting = true;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            m_MagicController.PlayMagicCircle(Magic.MagicRank.Rank2);
            m_IsChanting = true;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            m_MagicController.PlayMagicCircle(Magic.MagicRank.Rank3);
            m_IsChanting = true;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            m_MagicController.PlayMagicCircle(Magic.MagicRank.Rank4);
            m_IsChanting = true;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            m_MagicController.PlayMagicCircle(Magic.MagicRank.Rank5);
            m_IsChanting = true;
        }

        // Eキー：詠唱完了・魔法発動
        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("Eキー入力 / 詠唱中: " + m_IsChanting);

            if (m_IsChanting)
            {
                m_MagicController.CompleteChanting();
                m_IsChanting = false;
            }
        }
        // Qキー：詠唱キャンセル
        if (Input.GetKeyDown(KeyCode.Q) && m_IsChanting)
        {
            m_MagicController.StopMagicCircle();
            m_IsChanting = false;
        }
    }
}