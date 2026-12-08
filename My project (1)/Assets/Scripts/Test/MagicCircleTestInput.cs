
using UnityEngine;

public class MagicCircleTestInput : MonoBehaviour
{
    private MagicCircleController m_MagicCircleController;

    [SerializeField]
    private PlacementData m_PlacementData =
    new PlacementData();
    private void Awake()
    {
        m_MagicCircleController =
            GetComponent<MagicCircleController>();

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
    }
}
