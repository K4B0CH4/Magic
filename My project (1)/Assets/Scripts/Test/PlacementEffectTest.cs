
using System.Collections.Generic;
using UnityEngine;
using Effekseer;

/// <summary>
/// 配置位置にエフェクトを1個再生するテスト
/// </summary>
public class PlacementEffectTest : MonoBehaviour
{
    [Header("再生するエフェクト")]
    [SerializeField]
    private EffekseerEffectAsset m_Effect;

    [Header("配置設定")]
    [SerializeField]
    private PlacementData m_PlacementData =
        new PlacementData();

    [Header("エフェクト設定")]
    [SerializeField]
    private float m_Scale = 1.0f;

    [SerializeField]
    private float m_PlaySpeed = 1.0f;

    private List<EffekseerEmitter> m_Emitters =
        new List<EffekseerEmitter>();

    private void Update()
    {
        // Fキーでエフェクト再生
        if (Input.GetKeyDown(KeyCode.F))
        {
            PlayPlacementEffects();
        }
    }


    /// <summary>
    /// 配置位置すべてにエフェクトを再生
    /// </summary>
    private void PlayPlacementEffects()
    {
        if (m_Effect == null)
        {
            Debug.LogError("エフェクトが設定されていません。");
            return;
        }

        if (!EffekseerSystem.IsValid)
        {
            Debug.LogWarning("EffekseerSystemが初期化されていません。");
            return;
        }

        // 配置座標を取得
        List<PlacementPoint> points =
            PlacementGenerator.GenerateDetailed(
                m_PlacementData,
                transform
            );

        if (points.Count == 0)
        {
            return;
        }

        // 前回のエフェクトを停止・削除
        foreach (EffekseerEmitter emitter in m_Emitters)
        {
            if (emitter != null)
            {
                emitter.Stop();
                Destroy(emitter.gameObject);
            }
        }

        m_Emitters.Clear();

        // 生成された座標すべてにエフェクトを配置
        for (int i = 0; i < points.Count; i++)
        {
            PlacementPoint point = points[i];

            GameObject effectObject =
                new GameObject($"PlacementEffect_{i}");

            effectObject.transform.SetParent(transform, true);

            effectObject.transform.SetPositionAndRotation(
                point.Position,
                point.Rotation
            );

            effectObject.transform.localScale =
                Vector3.one * m_Scale;

            EffekseerEmitter emitter =
                effectObject.AddComponent<EffekseerEmitter>();

            emitter.EmitterScale =
                EffekseerEmitterScale.Local;

            emitter.speed = m_PlaySpeed;

            emitter.Play(m_Effect);

            m_Emitters.Add(emitter);
        }

        Debug.Log($"{points.Count}個のエフェクトを生成しました。");
    }

    private void OnDestroy()
    {
        foreach (EffekseerEmitter emitter in m_Emitters)
        {
            if (emitter != null)
            {
                emitter.Stop();
            }
        }

        m_Emitters.Clear();
    }
}
