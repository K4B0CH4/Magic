using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 生成された魔法全体の移動と、各パーツの向きを管理する
/// </summary>
public class MagicMovementController : MonoBehaviour
{
    private MagicMovementMode m_Mode;
    private float m_Speed;
    private Vector3 m_MoveDirection;

    private class DirectionalPart
    {
        public Transform Transform;
        public MagicPartDirectionMode Mode;
        public Quaternion InitialRotation;
        public Vector3 LocalDirectionAxis;
    }

    private readonly List<DirectionalPart> m_DirectionalParts
        = new List<DirectionalPart>();

    /// <summary>
    /// 移動設定を初期化
    /// </summary>
    public void Initialize(
        MagicMovementSettings settings,
        Vector3 initialDirection)
    {
        if (settings == null)
        {
            m_Mode = MagicMovementMode.Stationary;
            m_Speed = 0f;
        }
        else
        {
            m_Mode = settings.m_Mode;
            m_Speed = Mathf.Max(0f, settings.m_Speed);
        }

        m_MoveDirection = initialDirection.sqrMagnitude > 0.0001f
            ? initialDirection.normalized
            : transform.forward;
    }

    /// <summary>
    /// 移動方向を変更する
    /// </summary>
    public void SetMoveDirection(Vector3 direction)
    {
        if (direction.sqrMagnitude > 0.0001f)
        {
            m_MoveDirection = direction.normalized;
        }
    }

    /// <summary>
    /// 移動方向に応じて回転させるパーツを登録
    /// </summary>
    public void RegisterPart(
        Transform partTransform,
        MagicPartDirectionMode mode,
        Vector3 localDirectionAxis)
    {
        if (partTransform == null ||
            mode == MagicPartDirectionMode.Default)
        {
            return;
        }

        m_DirectionalParts.Add(new DirectionalPart
        {
            Transform = partTransform,
            Mode = mode,
            InitialRotation = partTransform.rotation,
            LocalDirectionAxis = localDirectionAxis.normalized
        });
    }

    private void Update()
    {
        // 魔法全体を移動
        if (m_Mode == MagicMovementMode.Forward && m_Speed > 0f)
        {
            transform.position +=
                m_MoveDirection * m_Speed * Time.deltaTime;
        }

        // 各パーツの向きを更新
        UpdatePartDirections();
    }

    /// <summary>
    /// 各パーツの向きを移動方向に合わせる
    /// </summary>
    private void UpdatePartDirections()
    {
        foreach (DirectionalPart part in m_DirectionalParts)
        {
            if (part.Transform == null)
                continue;

            Vector3 targetDirection =
                part.Mode == MagicPartDirectionMode.AlongMovement
                ? m_MoveDirection
                : -m_MoveDirection;

            Vector3 initialAxis =
                part.InitialRotation * part.LocalDirectionAxis;

            Quaternion correction =
                Quaternion.FromToRotation(
                    initialAxis,
                    targetDirection
                );

            part.Transform.rotation =
                correction * part.InitialRotation;
        }
    }
}