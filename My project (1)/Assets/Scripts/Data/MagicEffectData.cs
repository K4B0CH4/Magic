using UnityEngine;
using Effekseer;

[System.Serializable]
public class MagicEffectData
{
    [Header("魔法ランク")]
    public Magic.MagicRank m_Rank = Magic.MagicRank.Rank1;

    [Header("魔法陣")]
    public EffekseerEffectAsset m_MagicCircleEffect;

    // 展開開始までの遅延フレーム数
    [Header("展開タイミング")]
    [Min(0)]
    public int m_MagicCircleStartDelayFrames = 0;

    [Header("展開完了までの時間")]
    [Min(0)]
    public int m_MagicCircleExpandDurationFrames = 0;

    public float m_MagicCircleScale = 1.0f;

    public float m_MagicCirclePlaySpeed = 1.0f;
}