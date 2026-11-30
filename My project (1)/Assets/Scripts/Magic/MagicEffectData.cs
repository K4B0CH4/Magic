using UnityEngine;
using Effekseer;

[System.Serializable]
public class MagicEffectData
{
    [Header("魔法ランク")]
    public Magic.MagicRank m_Rank = Magic.MagicRank.Rank1;

    [Header("魔法陣")]
    public EffekseerEffectAsset m_MagicCircleEffect;

    public float m_MagicCircleScale = 1.0f;

    public float m_MagicCirclePlaySpeed = 1.0f;

    [Header("魔法本体")]
    public EffekseerEffectAsset m_MagicBodyEffect;

    public float m_MagicBodyScale = 1.0f;

    public float m_MagicBodyPlaySpeed = 1.0f;
}