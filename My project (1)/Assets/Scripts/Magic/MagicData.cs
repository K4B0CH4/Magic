using Effekseer;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "MagicData",
    menuName = "Magic/MagicData"
)]

public class MagicData : ScriptableObject
{
    [Header("基本情報")]
    public string m_MagicName;

    public Magic.MagicAttribute m_Attribute;

    [Header("基本性能")]
    public float Power = 10.0f;

    public float Speed = 5.0f;

    public float Range = 10.0f;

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
