using System.Collections.Generic;
using UnityEngine;
using Effekseer;

/// <summary>   
/// 魔法エフェクトの生成を管理するクラス
/// </summary>
public class MagicGenerator : MonoBehaviour
{
    [Header("魔法データ")]
    [SerializeField]
    private MagicData m_MagicData;

    [Header("魔法の生成位置")]
    [SerializeField]
    private Transform m_MagicSpawnPoint;                                                                       

    // 生成した魔法エフェクトを管理
    private List<EffekseerEmitter> m_MagicEmitters =
        new List<EffekseerEmitter>();

    private List<EffekseerEmitter> m_FadingEmitters =
    new List<EffekseerEmitter>();


    private void Update()
    {
        CleanupFadingEmitters();
    }


    /// <summary>
    /// 魔法の配置座標を取得
    /// </summary>
    private List<PlacementPoint> GeneratePlacementPoints()
    {
        // 魔法データの確認
        if (m_MagicData == null)
        {
            Debug.LogError("MagicDataが設定されていません。");
            return new List<PlacementPoint>();
        }

        // 配置設定の確認
        if (m_MagicData.m_PlacementSettings == null)
        {
            Debug.LogError("PlacementSettingsが設定されていません。");
            return new List<PlacementPoint>();
        }

        // 配置データを取得
        PlacementData placementData =
            m_MagicData.m_PlacementSettings.m_PlacementData;

        if (placementData == null)
        {
            Debug.LogError("PlacementDataが設定されていません。");
            return new List<PlacementPoint>();
        }

        Transform origin = m_MagicSpawnPoint != null
            ? m_MagicSpawnPoint
            : transform;

        return PlacementGenerator.GenerateDetailed(
            placementData,
            origin
        );


    }

    /// <summary>
    /// 魔法エフェクトの設定を取得
    /// </summary>
    private EffekseerEffectAsset GetMagicEffect()
    {
        if (m_MagicData == null)
        {
            Debug.LogError("MagicDataが設定されていません。");
            return null;
        }

        if (m_MagicData.m_EffectSettings == null)
        {
            Debug.LogError("MagicEffectSettingsが設定されていません。");
            return null;
        }

        EffekseerEffectAsset effect =
            m_MagicData.m_EffectSettings.m_MagicEffect;

        if (effect == null)
        {
            Debug.LogError("魔法エフェクトが設定されていません。");
            return null;
        }

        return effect;
    }

    /// <summary>
    /// 魔法エフェクトを配置・生成
    /// </summary>
    public void GenerateMagic()
    {
        // Effekseerの初期化確認
        if (!EffekseerSystem.IsValid)
        {
            Debug.LogWarning("EffekseerSystemが初期化されていません。");
            return;
        }

        // エフェクトを取得
        EffekseerEffectAsset effect = GetMagicEffect();

        if (effect == null)
        {
            return;
        }

        // 配置座標を取得
        List<PlacementPoint> points = GeneratePlacementPoints();

        if (points.Count == 0)
        {
            return;
        }

        // エフェクト設定を取得
        float scale = m_MagicData.m_EffectSettings.m_MagicScale;
        float playSpeed = m_MagicData.m_EffectSettings.m_MagicPlaySpeed;

        // 生成された座標すべてにエフェクトを配置
        for (int i = 0; i < points.Count; i++)
        {
            EffekseerEmitter emitter =
                PlacementEffectSpawner.Spawn(
                    effect,
                    points[i],
                    transform,
                    scale,
                    playSpeed,
                    $"MagicEffect_{i}"
                );

            if (emitter != null)
            {
                m_MagicEmitters.Add(emitter);
            }
        }

        Debug.Log($"{m_MagicEmitters.Count}個の魔法エフェクトを生成しました。");
    }

    /// <summary>
    /// 生成した魔法エフェクトを停止・削除
    /// </summary>
    public void StopMagic()
    {
        foreach (EffekseerEmitter emitter in m_MagicEmitters)
        {
            if (emitter != null)
            {
                // フェードアウト開始
                emitter.SendTrigger(0);

                // フェードアウト管理へ移動
                m_FadingEmitters.Add(emitter);
            }
        }

        // 再生中リストを空にする
        m_MagicEmitters.Clear();
    }

    /// <summary>
    /// フェードアウトが完了したエフェクトを整理
    /// </summary>
    private void CleanupFadingEmitters()
    {
        for (int i = m_FadingEmitters.Count - 1; i >= 0; i--)
        {
            EffekseerEmitter emitter = m_FadingEmitters[i];

            if (emitter == null)
            {
                m_FadingEmitters.RemoveAt(i);
                continue;
            }

            // エフェクトの再生が終了したら削除
            if (!emitter.exists)
            {
                Destroy(emitter.gameObject);
                m_FadingEmitters.RemoveAt(i);
            }
        }
    }

    /// <summary>
    /// オブジェクト破棄時の処理
    /// </summary>
    private void OnDestroy()
    {
        // 再生中のエフェクトを停止
        foreach (EffekseerEmitter emitter in m_MagicEmitters)
        {
            if (emitter != null)
            {
                emitter.Stop();
            }
        }

        // フェードアウト中のエフェクトを停止
        foreach (EffekseerEmitter emitter in m_FadingEmitters)
        {
            if (emitter != null)
            {
                emitter.Stop();
            }
        }

        m_MagicEmitters.Clear();
        m_FadingEmitters.Clear();
    }
}