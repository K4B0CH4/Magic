
using System.Collections.Generic;
using UnityEngine;
using Effekseer;

[CreateAssetMenu(
    fileName = "MagicEffectSettings",
    menuName = "Magic/MagicEffectSettings"
)]
public class MagicEffectSettings : ScriptableObject
{
    [Header("Manaエフェクト")]
    public EffekseerEffectAsset m_ManaEffect;

    [Min(0)]
    public int m_ManaGenerationDurationFrames = 0;

    public float m_ManaScale = 1.0f;
    public float m_ManaPlaySpeed = 1.0f;


    [Header("Concentrationエフェクト")]
    public EffekseerEffectAsset m_ConcentrationEffect;

    public float m_ConcentrationScale = 1.0f;
    public float m_ConcentrationPlaySpeed = 1.0f;


    [Header("生成する魔法")]
    public EffekseerEffectAsset m_MagicEffect;

    public float m_MagicScale = 1.0f;
    public float m_MagicPlaySpeed = 1.0f;


    [Header("ランク別エフェクト設定")]
    public List<MagicEffectData> m_EffectDataList
        = new List<MagicEffectData>();
}
