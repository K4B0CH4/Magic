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

        // Fキー：魔法生成
        if (Input.GetKeyDown(KeyCode.F))
        {
            m_MagicGenerator.GenerateMagic();
        }

        // Gキー：魔法停止
        if (Input.GetKeyDown(KeyCode.G))
        {
            m_MagicGenerator.StopMagic();
        }
    }
}