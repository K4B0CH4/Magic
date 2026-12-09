using UnityEngine;
using Effekseer;

/// <summary>
/// AIが選択する魔法パーツの分類
/// </summary>
public enum MagicPartType
{
    Core,       // 魔法の本体
    Trail,      // 軌跡
    Impact,     // 着弾・爆発
    Support,    // 補助エフェクト
    Particle    // 浮遊粒子・火の粉
}

/// <summary>
/// 魔法パーツのデータ
/// </summary>
[System.Serializable]
public class MagicPartData
{
    [Header("識別情報")]
    public string m_PartId;
    public string m_PartName;

    [TextArea(2, 5)]
    public string m_Description;

    [Header("パーツの分類")]
    public MagicPartType m_PartType;

    [Header("Effekseer素材")]
    public EffekseerEffectAsset m_Effect;

    [Header("初期設定")]
    [Min(0.01f)]
    public float m_DefaultScale = 1.0f;

    [Min(0.01f)]
    public float m_DefaultPlaySpeed = 1.0f;
}