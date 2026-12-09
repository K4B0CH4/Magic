
using UnityEngine;

public class MagicCircleTestInput : MonoBehaviour
{
    private MagicController m_MagicCircleController;

    [Header("魔法データ")]
    [SerializeField]
    private MagicData m_MagicData;
    private void Awake()
    {
        m_MagicCircleController =
            GetComponent<MagicController>();

        if (m_MagicCircleController == null)
        {
            Debug.LogError(
                "MagicCircleControllerが見つかりません。"
            );
        }
    }

    private void Update()
    {
        // キー3：Rank3の魔法陣を再生
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            m_MagicCircleController.PlayMagicCircle(
                Magic.MagicRank.Rank3
            );
        }

        // Cキー：ManaとConcentrationだけ停止
        if (Input.GetKeyDown(KeyCode.C))
        {
            m_MagicCircleController.StopManaAndConcentration();
        }

        // Xキー：すべて停止
        if (Input.GetKeyDown(KeyCode.X))
        {
            m_MagicCircleController.StopMagicCircle();
        }

        // Spaceキー：詠唱完了・魔法発動
        if (Input.GetKeyDown(KeyCode.Space))
        {
            m_MagicCircleController.CompleteChanting();
        }
    }
}
