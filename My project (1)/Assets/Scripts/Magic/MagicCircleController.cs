
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Effekseer;

public class MagicCircleController : MonoBehaviour
{
    [Header("魔法データ")]
    [SerializeField]
    private MagicData m_MagicData;

    [Header("魔法陣の生成位置")]
    [SerializeField]
    private Transform m_MagicCircleRoot;

    // 再生中の魔法陣エミッター
    private readonly List<EffekseerEmitter> m_ActiveEmitters
        = new List<EffekseerEmitter>();

    // 魔法陣の再生コルーチン
    private Coroutine m_PlayMagicCircleCoroutine;

    // 魔法陣を再生
    public void PlayMagicCircle(Magic.MagicRank targetRank)
    {
        if (m_MagicData == null)
        {
            Debug.LogError("MagicDataが設定されていません。");
            return;
        }

        if (!EffekseerSystem.IsValid)
        {
            Debug.LogWarning("EffekseerSystemが初期化されていません。");
            return;
        }

        // 前回の魔法陣を停止
        StopMagicCircle();

        // 段階的な再生を開始
        m_PlayMagicCircleCoroutine =
            StartCoroutine(PlayMagicCircleRoutine(targetRank));
    }

    // 魔法陣を段階的に再生
    private IEnumerator PlayMagicCircleRoutine(
        Magic.MagicRank targetRank)
    {
        Transform root = m_MagicCircleRoot != null
            ? m_MagicCircleRoot
            : transform;

        // 再生開始時のフレーム
        int startFrame = Time.frameCount;

        int rankValue = Mathf.Clamp((int)targetRank, 1, 5);

        // 指定ランクまでの魔法陣を順番に確認
        for (int rank = 1; rank <= rankValue; rank++)
        {
            MagicEffectData effectData =
                m_MagicData.m_EffectDataList.Find(
                    data => data != null && (int)data.m_Rank == rank
                );

            if (effectData == null ||
                effectData.m_MagicCircleEffect == null)
            {
                continue;
            }

            // 指定フレームまで待機
            int delayFrames =
                Mathf.Max(0, effectData.m_MagicCircleStartDelayFrames);

            while (Time.frameCount - startFrame < delayFrames)
            {
                yield return null;
            }

            // エフェクト用GameObjectを生成
            GameObject effectObject =
                new GameObject($"MagicCircle_Rank{rank}");

            effectObject.transform.SetParent(root, false);

            effectObject.transform.localPosition = Vector3.zero;
            effectObject.transform.localRotation = Quaternion.identity;

            effectObject.transform.localScale =
                Vector3.one * effectData.m_MagicCircleScale;

            // EffekseerEmitterを追加
            EffekseerEmitter emitter =
                effectObject.AddComponent<EffekseerEmitter>();

            emitter.EmitterScale = EffekseerEmitterScale.Local;
            emitter.speed = effectData.m_MagicCirclePlaySpeed;

            // エフェクト再生
            emitter.Play(effectData.m_MagicCircleEffect);

            m_ActiveEmitters.Add(emitter);
        }
    }

    // 魔法陣を停止
    public void StopMagicCircle()
    {
        // 待機中の再生処理を停止
        if (m_PlayMagicCircleCoroutine != null)
        {
            StopCoroutine(m_PlayMagicCircleCoroutine);
            m_PlayMagicCircleCoroutine = null;
        }

        // 再生中のエフェクトを停止
        foreach (EffekseerEmitter emitter in m_ActiveEmitters)
        {
            if (emitter == null)
            {
                continue;
            }

            emitter.Stop();
            Destroy(emitter.gameObject);
        }

        m_ActiveEmitters.Clear();
    }

    // 再生終了したエミッターを整理
    private void Update()
    {
        for (int i = m_ActiveEmitters.Count - 1; i >= 0; i--)
        {
            EffekseerEmitter emitter = m_ActiveEmitters[i];

            if (emitter == null || !emitter.exists)
            {
                if (emitter != null)
                {
                    Destroy(emitter.gameObject);
                }

                m_ActiveEmitters.RemoveAt(i);
            }
        }
    }

    private void OnDestroy()
    {
        StopMagicCircle();
    }
}
