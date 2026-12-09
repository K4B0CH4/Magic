using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Effekseer;

public class MagicController : MonoBehaviour
{
    [Header("魔法データ")]
    [SerializeField]
    private MagicData m_MagicData;

    [Header("魔法陣の生成位置")]
    [SerializeField]
    private Transform m_MagicCircleRoot;

    [Header("魔法生成")]
    [SerializeField]
    private MagicGenerator m_MagicGenerator;

    // 再生中の魔法陣
    private readonly List<EffekseerEmitter> m_ActiveMagicCircleEmitters
        = new List<EffekseerEmitter>();

    // 再生中のMana・Concentration
    private readonly List<EffekseerEmitter> m_ActiveOtherEmitters
        = new List<EffekseerEmitter>();

    // フェードアウト中のエミッター
    private readonly List<EffekseerEmitter> m_FadingEmitters
        = new List<EffekseerEmitter>();

    // 再生コルーチン
    private Coroutine m_PlayMagicCircleCoroutine;

    // 魔法陣の再生開始
    public void PlayMagicCircle(Magic.MagicRank targetRank)
    {
        if (m_MagicData == null)
        {
            Debug.LogError("MagicDataが設定されていません。");
            return;
        }
        if (m_MagicData.m_EffectSettings == null)
        {
            Debug.LogError("MagicEffectSettingsが設定されていません。");
            return;
        }
        if (!EffekseerSystem.IsValid)
        {
            Debug.LogWarning("EffekseerSystemが初期化されていません。");
            return;
        }

        // 前回のエフェクトをフェードアウト
        StopMagicCircle();

        m_PlayMagicCircleCoroutine =
            StartCoroutine(PlayMagicCircleRoutine(targetRank));
    }

    // エフェクト生成
    private EffekseerEmitter CreateEmitter(
        Transform root,
        string objectName,
        EffekseerEffectAsset effect,
        float scale,
        float playSpeed)
    {
        if (effect == null)
        {
            return null;
        }

        GameObject effectObject = new GameObject(objectName);

        effectObject.transform.SetParent(root, false);
        effectObject.transform.localPosition = Vector3.zero;
        effectObject.transform.localRotation = Quaternion.identity;
        effectObject.transform.localScale = Vector3.one * scale;

        EffekseerEmitter emitter =
            effectObject.AddComponent<EffekseerEmitter>();

        emitter.EmitterScale = EffekseerEmitterScale.Local;
        emitter.speed = playSpeed;

        emitter.Play(effect);

        return emitter;
    }

    // 魔法の展開処理
    private IEnumerator PlayMagicCircleRoutine(
        Magic.MagicRank targetRank)
    {
        Transform root = m_MagicCircleRoot != null
            ? m_MagicCircleRoot
            : transform;

        // =================================
        // 1. Manaの生成
        // =================================

        int manaStartFrame = Time.frameCount;

        EffekseerEmitter manaEmitter = CreateEmitter(
            root,
            "Mana",
            m_MagicData.m_EffectSettings.m_ManaEffect,
            m_MagicData.m_EffectSettings.m_ManaScale,
            m_MagicData.m_EffectSettings.m_ManaPlaySpeed
        );

        if (manaEmitter != null)
        {
            m_ActiveOtherEmitters.Add(manaEmitter);
        }

        // Mana生成後、魔法陣展開まで待機
        int manaWaitFrames =
            Mathf.Max(0, m_MagicData.m_EffectSettings.m_ManaGenerationDurationFrames);

        while (Time.frameCount - manaStartFrame < manaWaitFrames)
        {
            yield return null;
        }

        // =================================
        // 2. 魔法陣の段階的な展開
        // =================================

        int circleStartFrame = Time.frameCount;

        int rankValue = Mathf.Clamp((int)targetRank, 1, 5);

        int lastExpandEndFrame = 0;

        bool hasMagicCircle = false;

        for (int rank = 1; rank <= rankValue; rank++)
        {
            MagicEffectData effectData =
                m_MagicData.m_EffectSettings.m_EffectDataList.Find(
                    data => data != null && (int)data.m_Rank == rank
                );

            if (effectData == null ||
                effectData.m_MagicCircleEffect == null)
            {
                continue;
            }

            int delayFrames = Mathf.Max(
                0,
                effectData.m_MagicCircleStartDelayFrames
            );

            // 展開開始タイミングまで待機
            while (Time.frameCount - circleStartFrame < delayFrames)
            {
                yield return null;
            }

            // 魔法陣生成
            EffekseerEmitter circleEmitter = CreateEmitter(
                root,
                $"MagicCircle_Rank{rank}",
                effectData.m_MagicCircleEffect,
                effectData.m_MagicCircleScale,
                effectData.m_MagicCirclePlaySpeed
            );

            if (circleEmitter != null)
            {
                m_ActiveMagicCircleEmitters.Add(circleEmitter);
                hasMagicCircle = true;
            }

            // このランクの展開完了予定フレーム
            int expandDuration = Mathf.Max(
                0,
                effectData.m_MagicCircleExpandDurationFrames
            );

            int expandEndFrame = delayFrames + expandDuration;

            lastExpandEndFrame = Mathf.Max(
                lastExpandEndFrame,
                expandEndFrame
            );
        }

        if (!hasMagicCircle)
        {
            yield break;
        }

        // =================================
        // 3. すべての魔法陣の展開完了待ち
        // =================================

        while (Time.frameCount - circleStartFrame < lastExpandEndFrame)
        {
            yield return null;
        }

        // =================================
        // 4. Concentrationの生成
        // =================================

        EffekseerEmitter concentrationEmitter = CreateEmitter(
            root,
            "FlameMagicConcentration",
            m_MagicData.m_EffectSettings.m_ConcentrationEffect,
            m_MagicData.m_EffectSettings.m_ConcentrationScale,
            m_MagicData.m_EffectSettings.m_ConcentrationPlaySpeed
        );

        if (concentrationEmitter != null)
        {
            m_ActiveOtherEmitters.Add(concentrationEmitter);
        }
    }

    // エミッターをフェードアウト管理へ移動
    private void FadeOutEmitters(
        List<EffekseerEmitter> emitters)
    {
        foreach (EffekseerEmitter emitter in emitters)
        {
            if (emitter == null)
            {
                continue;
            }

            emitter.SendTrigger(0);

            m_FadingEmitters.Add(emitter);
        }

        emitters.Clear();
    }

    public void StopManaAndConcentration()
    {
        FadeOutEmitters(m_ActiveOtherEmitters);
    }

    /// <summary>
    /// 詠唱完了・魔法発動
    /// </summary>
    public void CompleteChanting()
    {
        if (m_MagicGenerator == null)
        {
            Debug.LogError("MagicGeneratorが設定されていません。");
            StopManaAndConcentration();
            return;
        }

        // 魔法を発動
        m_MagicGenerator.GenerateMagic();

        // ManaとConcentrationをフェードアウト
        StopManaAndConcentration();
    }

    // すべてのエフェクトをフェードアウト
    public void StopMagicCircle()
    {
        if (m_PlayMagicCircleCoroutine != null)
        {
            StopCoroutine(m_PlayMagicCircleCoroutine);
            m_PlayMagicCircleCoroutine = null;
        }

        FadeOutEmitters(m_ActiveMagicCircleEmitters);
        FadeOutEmitters(m_ActiveOtherEmitters);
    }

    // 終了したエミッターを整理
    private void CleanupEmitters(
        List<EffekseerEmitter> emitters)
    {
        for (int i = emitters.Count - 1; i >= 0; i--)
        {
            EffekseerEmitter emitter = emitters[i];

            if (emitter == null)
            {
                emitters.RemoveAt(i);
                continue;
            }

            if (!emitter.exists)
            {
                Destroy(emitter.gameObject);
                emitters.RemoveAt(i);
            }
        }
    }

    private void Update()
    {
        CleanupEmitters(m_ActiveMagicCircleEmitters);
        CleanupEmitters(m_ActiveOtherEmitters);
        CleanupEmitters(m_FadingEmitters);
    }

    // オブジェクト破棄時の処理
    private void OnDestroy()
    {
        if (m_PlayMagicCircleCoroutine != null)
        {
            StopCoroutine(m_PlayMagicCircleCoroutine);
            m_PlayMagicCircleCoroutine = null;
        }

        StopAllEmitters(m_ActiveMagicCircleEmitters);
        StopAllEmitters(m_ActiveOtherEmitters);
        StopAllEmitters(m_FadingEmitters);
    }

    // 即時停止
    private void StopAllEmitters(
        List<EffekseerEmitter> emitters)
    {
        foreach (EffekseerEmitter emitter in emitters)
        {
            if (emitter != null)
            {
                emitter.Stop();
            }
        }

        emitters.Clear();
    }
}