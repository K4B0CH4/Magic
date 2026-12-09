
using System.Collections.Generic;
using UnityEngine;
using Effekseer;

/// <summary>
/// 配置位置にエフェクトを1個再生するテスト
/// </summary>
public class PlacementEffectTest : MonoBehaviour
{
    [Header("魔法データ")]
    [SerializeField]
    private MagicData m_MagicData;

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
        if (m_MagicData == null ||
            m_MagicData.m_EffectSettings == null)
        {
            Debug.LogError("MagicDataまたはMagicEffectSettingsが設定されていません。");
            return;
        }

        // エフェクトを取得
        EffekseerEffectAsset effect =
            m_MagicData.m_EffectSettings.m_MagicEffect;

        if (effect == null)
        {
            Debug.LogError("魔法エフェクトが設定されていません。");
            return;
        }

        if (!EffekseerSystem.IsValid)
        {
            Debug.LogWarning("EffekseerSystemが初期化されていません。");
            return;
        }

        // 魔法データの確認
        if (m_MagicData == null)
        {
            Debug.LogError("MagicDataが設定されていません。");
            return;
        }

        // 配置設定アセットの確認
        if (m_MagicData.m_PlacementSettings == null)
        {
            Debug.LogError("PlacementSettingsが設定されていません。");
            return;
        }

        // 配置データを取得
        PlacementData placementData =
            m_MagicData.m_PlacementSettings.m_PlacementData;

        // 配置座標を生成
        List<PlacementPoint> points =
            PlacementGenerator.GenerateDetailed(
                placementData,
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

            // エフェクト生成処理を呼び出す
            EffekseerEmitter emitter =
                PlacementEffectSpawner.Spawn(
                    effect,
                    point,
                    transform,
                    m_Scale,
                    m_PlaySpeed,
                    $"PlacementEffect_{i}"
                );

            // 生成できたエミッターを管理する
            if (emitter != null)
            {
                m_Emitters.Add(emitter);
            }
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
