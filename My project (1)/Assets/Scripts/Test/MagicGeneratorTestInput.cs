using UnityEngine;

/// <summary>
/// MagicGeneratorの動作確認用入力
/// </summary>
public class MagicGeneratorTestInput : MonoBehaviour
{
    private MagicGenerator m_MagicGenerator;

    private void Awake()
    {
        m_MagicGenerator = GetComponent<MagicGenerator>();

        if (m_MagicGenerator == null)
        {
            Debug.LogError("MagicGeneratorが見つかりません。");
        }
    }

    private void Update()
    {
        if (m_MagicGenerator == null)
        {
            return;
        }

        // カメラの向きを魔法の移動方向に反映
        Camera mainCamera = Camera.main;

        // Fキー：生成プランに従って魔法を生成
        if (Input.GetKeyDown(KeyCode.F))
        {
            m_MagicGenerator.GenerateMagicFromPlan();
        }
        // Gキー：魔法停止
        if (Input.GetKeyDown(KeyCode.G))
        {
            m_MagicGenerator.StopMagic();
        }
    }
}