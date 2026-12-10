using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 移動方向に対するエフェクトの向き
/// </summary>
public enum MagicPartDirectionMode
{
    Default,          // 素材本来の向き
    AlongMovement,    // 移動方向と同じ向き
    OppositeMovement  // 移動方向と逆向き
}

/// <summary>
/// 魔法全体の移動方式
/// </summary>
public enum MagicMovementMode
{
    Stationary, // その場にとどまる
    Forward     // 前方へ移動する
}

/// <summary>
/// 魔法全体の移動設定
/// </summary>
[Serializable]
public class MagicMovementSettings
{
    [Header("移動方式")]
    public MagicMovementMode m_Mode
        = MagicMovementMode.Stationary;

    [Header("移動速度")]
    [Min(0f)]
    public float m_Speed = 5f;
}

/// <summary>
/// 魔法を構成する1つのパーツの使用指示
/// </summary>
[Serializable]
public class MagicPartInstruction
{
    [Header("使用するパーツ")]
    public string m_PartId;

    [Header("配置設定")]
    public PlacementData m_Placement
        = new PlacementData();

    [Header("移動方向との向き")]
    public MagicPartDirectionMode m_DirectionMode
    = MagicPartDirectionMode.Default;
}

/// <summary>
/// AIが生成する魔法全体の構成
/// </summary>
[Serializable]
public class MagicGenerationPlan
{
    [Header("使用する魔法パーツ")]
    public List<MagicPartInstruction> m_Parts
        = new List<MagicPartInstruction>();

    [Header("魔法全体の移動")]
    public MagicMovementSettings m_Movement
    = new MagicMovementSettings();
}

