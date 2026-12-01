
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

    // 再生中のエミッター
    private readonly List<EffekseerEmitter> m_ActiveEmitters
        = new List<EffekseerEmitter>();

    // フェードアウト中のエミッター
    private readonly List<EffekseerEmitter> m_FadingEmitters
        = new List<EffekseerEmitter>();

    // 再生コルーチン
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

        // 前回の魔法陣をフェードアウト
        StopMagicCircle();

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

        int startFrame = Time.frameCount;

        int rankValue = Mathf.Clamp((int)targetRank, 1, 5);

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

            int delayFrames =
                Mathf.Max(0, effectData.m_MagicCircleStartDelayFrames);

            while (Time.frameCount - startFrame < delayFrames)
            {
                yield return null;
            }

            GameObject effectObject =
                new GameObject($"MagicCircle_Rank{rank}");

            effectObject.transform.SetParent(root, false);
            effectObject.transform.localPosition = Vector3.zero;
            effectObject.transform.localRotation = Quaternion.identity;

            effectObject.transform.localScale =
                Vector3.one * effectData.m_MagicCircleScale;

            EffekseerEmitter emitter =
                effectObject.AddComponent<EffekseerEmitter>();

            emitter.EmitterScale = EffekseerEmitterScale.Local;
            emitter.speed = effectData.m_MagicCirclePlaySpeed;

            emitter.Play(effectData.m_MagicCircleEffect);

            m_ActiveEmitters.Add(emitter);
        }
    }

    // 魔法陣をフェードアウト
    public void StopMagicCircle()
    {
        // 待機中の再生を停止
        if (m_PlayMagicCircleCoroutine != null)
        {
            StopCoroutine(m_PlayMagicCircleCoroutine);
            m_PlayMagicCircleCoroutine = null;
        }

        // 再生中のエフェクトにトリガーを送信
        foreach (EffekseerEmitter emitter in m_ActiveEmitters)
        {
            if (emitter == null)
            {
                continue;
            }

            emitter.SendTrigger(0);

            // フェードアウト管理へ移動
            m_FadingEmitters.Add(emitter);
        }

        // 再生中リストを空にする
        m_ActiveEmitters.Clear();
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

            // エフェクトが完全に終了したら削除
            if (!emitter.exists)
            {
                Destroy(emitter.gameObject);
                emitters.RemoveAt(i);
            }
        }
    }

    private void Update()
    {
        CleanupEmitters(m_ActiveEmitters);
        CleanupEmitters(m_FadingEmitters);
    }

    // オブジェクト破棄時は即時停止して後片付け
    private void OnDestroy()
    {
        if (m_PlayMagicCircleCoroutine != null)
        {
            StopCoroutine(m_PlayMagicCircleCoroutine);
            m_PlayMagicCircleCoroutine = null;
        }

        foreach (EffekseerEmitter emitter in m_ActiveEmitters)
        {
            if (emitter == null) continue;

            emitter.Stop();
        }

        foreach (EffekseerEmitter emitter in m_FadingEmitters)
        {
            if (emitter == null) continue;

            emitter.Stop();
        }

        m_ActiveEmitters.Clear();
        m_FadingEmitters.Clear();
    }
}
