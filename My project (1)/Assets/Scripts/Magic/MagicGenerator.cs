using System.Collections.Generic;
using UnityEngine;
using Effekseer;
using System.Collections;
using static MagicGenerationPlan;

/// <summary>   
/// 魔法エフェクトの生成を管理するクラス
/// </summary>
public class MagicGenerator : MonoBehaviour
{
    [Header("魔法データ")]
    [SerializeField]
    private MagicData m_MagicData;

    [Header("魔法パーツデータベース")]
    [SerializeField]
    private MagicPartDatabase m_PartDatabase;

    [Header("魔法生成プラン")]
    [SerializeField]
    private MagicGenerationPlan m_GenerationPlan
        = new MagicGenerationPlan();

    [Header("魔法の生成位置")]
    [SerializeField]
    private Transform m_MagicSpawnPoint;

    [Header("着弾エフェクトの設定")]
    [SerializeField]
    [Min(0f)]
    private float m_ImpactEffectStopRootDelay = 0.5f;

    // 生成した魔法エフェクトを管理
    private List<EffekseerEmitter> m_MagicEmitters =
        new List<EffekseerEmitter>();

    private List<EffekseerEmitter> m_FadingEmitters =
    new List<EffekseerEmitter>();

    // 生成した魔法Rootを管理
    private List<GameObject> m_MagicRoots =
        new List<GameObject>();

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
    /// 生成した魔法エフェクトを停止する
    /// </summary>
    public void StopMagic()
    {
        // 魔法全体の移動を停止
        foreach (GameObject magicRoot in m_MagicRoots)
        {
            if (magicRoot == null)
                continue;

            MagicMovementController controller =
                magicRoot.GetComponent<MagicMovementController>();

            if (controller != null)
            {
                controller.enabled = false;
            }
        }

        // エフェクトのフェードアウト開始
        foreach (EffekseerEmitter emitter in m_MagicEmitters)
        {
            if (emitter != null)
            {
                emitter.SendTrigger(0);
                m_FadingEmitters.Add(emitter);
            }
        }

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

        // エフェクトがすべて消えたRootを削除
        for (int i = m_MagicRoots.Count - 1; i >= 0; i--)
        {
            GameObject magicRoot = m_MagicRoots[i];

            if (magicRoot == null)
            {
                m_MagicRoots.RemoveAt(i);
                continue;
            }

            // 子エフェクトが残っていなければRootを削除
            if (magicRoot.transform.childCount == 0)
            {
                Destroy(magicRoot);
                m_MagicRoots.RemoveAt(i);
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

    /// <summary>
    /// Part IDから魔法パーツを検索する
    /// </summary>
    private MagicPartData FindPartData(string partId)
    {
        if (m_PartDatabase == null)
        {
            Debug.LogError(
                "MagicPartDatabaseが設定されていません。"
            );
            return null;
        }

        if (string.IsNullOrEmpty(partId))
        {
            Debug.LogWarning("Part IDが指定されていません。");
            return null;
        }

        if (m_GenerationPlan.m_Movement == null)
        {
            Debug.LogWarning("魔法の移動設定がありません。");
            return null;
        }

        // 全属性グループから検索
        foreach (MagicPartGroup group in m_PartDatabase.Groups)
        {
            if (group == null || group.m_Parts == null)
            {
                continue;
            }

            foreach (MagicPartData part in group.m_Parts)
            {
                if (part != null && part.m_PartId == partId)
                {
                    return part;
                }
            }
        }

        Debug.LogWarning(
            $"魔法パーツが見つかりません。Part ID: {partId}"
        );

        return null;
    }

    /// <summary>
    /// 生成プランに従って魔法を生成する
    /// </summary>
    public void GenerateMagicFromPlan()
    {
        if (!EffekseerSystem.IsValid)
        {
            Debug.LogWarning(
                "EffekseerSystemが初期化されていません。"
            );
            return;
        }

        if (m_GenerationPlan == null ||
            m_GenerationPlan.m_Parts == null ||
            m_GenerationPlan.m_Parts.Count == 0)
        {
            Debug.LogWarning("魔法生成プランが空です。");
            return;
        }

        Transform origin = m_MagicSpawnPoint != null
            ? m_MagicSpawnPoint
            : transform;

        // 魔法全体を管理するRootを生成
        GameObject magicRoot = new GameObject("GeneratedMagic");
        m_MagicRoots.Add(magicRoot);

        magicRoot.transform.SetPositionAndRotation(
            origin.position,
            origin.rotation
        );

        // 移動制御を追加
        MagicMovementController movementController =
            magicRoot.AddComponent<MagicMovementController>();

        movementController.Initialize(
            m_GenerationPlan.m_Movement,
            origin.forward
        );

        // 衝突判定用のRigidbody
        Rigidbody rb = magicRoot.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        // 衝突判定用のSphereCollider
        SphereCollider hitCollider =
            magicRoot.AddComponent<SphereCollider>();

        hitCollider.isTrigger = true;
        hitCollider.radius =
            m_GenerationPlan.m_Movement.m_HitRadius;

        // 衝突検知を追加
        MagicImpactDetector impactDetector =
            magicRoot.AddComponent<MagicImpactDetector>();

        // 衝突イベントをMagicGeneratorに通知
        impactDetector.OnImpact += (point, normal) =>
        {
            HandleMagicImpact(magicRoot, point, normal);
        };

        int generatedCount = 0;

        // 生成プランの各パーツを処理
        for (int i = 0; i < m_GenerationPlan.m_Parts.Count; i++)
        {
            MagicPartInstruction instruction =
               m_GenerationPlan.m_Parts[i];

            // nullチェックを先に行う
            if (instruction == null) continue;

            // 魔法生成時に発動するパーツだけを処理
            if (instruction.m_ActivationTiming !=
                MagicPartActivationTiming.OnCast)
            {
                continue;
            }

            // パーツデータを検索
            MagicPartData part =
                FindPartData(instruction.m_PartId);

            if (part == null || part.m_Effect == null)
                continue;

            if (instruction.m_Placement == null)
                continue;

            // 配置位置と回転を計算
            List<PlacementPoint> points =
                PlacementGenerator.GenerateDetailed(
                    instruction.m_Placement,
                    origin
                );

            // エフェクトを生成
            for (int j = 0; j < points.Count; j++)
            {
                EffekseerEmitter emitter =
                    PlacementEffectSpawner.Spawn(
                        part.m_Effect,
                        points[j],
                        magicRoot.transform,
                        part.m_DefaultScale,
                        part.m_DefaultPlaySpeed,
                        $"{part.m_PartId}_{i}_{j}"
                    );

                if (emitter != null)
                {
                    m_MagicEmitters.Add(emitter);

                    movementController.RegisterPart(
                        emitter.transform,
                        instruction.m_DirectionMode,
                        Vector3.up
                    );

                    generatedCount++;
                }
            }
        }

        Debug.Log(
            $"{generatedCount}個の魔法パーツを生成しました。"
        );
    }

    /// <summary>
    /// 生成済み魔法の移動方向を変更する
    /// </summary>
    public void SetMoveDirection(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.0001f)
        {
            return;
        }

        foreach (GameObject magicRoot in m_MagicRoots)
        {
            if (magicRoot == null)
                continue;

            MagicMovementController controller =
                magicRoot.GetComponent<MagicMovementController>();

            if (controller != null)
            {
                controller.SetMoveDirection(direction);
            }
        }
    }

    /// <summary>
    /// 魔法が着弾したときの処理
    /// </summary>
    private void HandleMagicImpact(
        GameObject magicRoot,
        Vector3 impactPoint,
        Vector3 impactNormal)
    {
        if (magicRoot == null || m_GenerationPlan == null)
            return;

        // 魔法の移動と衝突判定を停止
        MagicMovementController movement =
            magicRoot.GetComponent<MagicMovementController>();

        if (movement != null)
            movement.enabled = false;

        Collider hitCollider =
            magicRoot.GetComponent<Collider>();

        if (hitCollider != null)
            hitCollider.enabled = false;

        // 衝突した魔法のエフェクトをフェードアウト
        for (int i = m_MagicEmitters.Count - 1; i >= 0; i--)
        {
            EffekseerEmitter emitter = m_MagicEmitters[i];

            if (emitter != null &&
                emitter.transform.IsChildOf(magicRoot.transform))
            {
                emitter.SendTrigger(0);
                emitter.StopRoot();

                m_FadingEmitters.Add(emitter);
                m_MagicEmitters.RemoveAt(i);
            }
        }

        // 着弾位置と向きを設定
        if (impactNormal.sqrMagnitude < 0.0001f)
            impactNormal = -magicRoot.transform.forward;

        impactNormal.Normalize();

        Vector3 up = Mathf.Abs(
            Vector3.Dot(impactNormal, Vector3.up)
        ) > 0.99f ? Vector3.forward : Vector3.up;

        GameObject impactOriginObject =
            new GameObject("MagicImpactOrigin");

        Transform impactOrigin = impactOriginObject.transform;

        impactOrigin.SetPositionAndRotation(
            impactPoint,
            Quaternion.LookRotation(impactNormal, up)
        );

        // OnImpactのパーツを生成
        for (int i = 0; i < m_GenerationPlan.m_Parts.Count; i++)
        {
            MagicPartInstruction instruction =
                m_GenerationPlan.m_Parts[i];

            if (instruction == null ||
                instruction.m_ActivationTiming !=
                MagicPartActivationTiming.OnImpact)
                continue;

            MagicPartData part =
                FindPartData(instruction.m_PartId);

            if (part == null || part.m_Effect == null ||
                instruction.m_Placement == null)
                continue;

            List<PlacementPoint> points =
                PlacementGenerator.GenerateDetailed(
                    instruction.m_Placement,
                    impactOrigin
                );

            for (int j = 0; j < points.Count; j++)
            {
                EffekseerEmitter emitter =
                    PlacementEffectSpawner.Spawn(
                        part.m_Effect,
                        points[j],
                        null,
                        part.m_DefaultScale,
                        part.m_DefaultPlaySpeed,
                        $"Impact_{part.m_PartId}_{i}_{j}"
                    );

                if (emitter != null)
                {
                    // 削除待ちリストに登録
                    m_FadingEmitters.Add(emitter);

                    // 少し再生してから発生元を停止
                    StartCoroutine(
                        SendStopTriggerAfterDelay(
                            emitter,
                            m_ImpactEffectStopRootDelay
                        )
                    );
                }
            }
        }

        Destroy(impactOriginObject);

        Debug.Log("着弾演出を生成しました。");
    }

    /// <summary>
    /// 指定時間後にEffekseerの発生元を停止する
    /// </summary>
    private IEnumerator SendStopTriggerAfterDelay(
        EffekseerEmitter emitter,
        float delay)
    {
        yield return new WaitForSeconds(delay);

        if (emitter != null)
        {
            emitter.SendTrigger(0);
            emitter.StopRoot();
        }
    }
}