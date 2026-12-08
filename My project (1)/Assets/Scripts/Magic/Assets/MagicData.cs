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

    [Header("外部設定アセット")]
    public MagicEffectSettings m_EffectSettings;

    [Header("配置設定アセット")]
    public PlacementSettings m_PlacementSettings;
}
