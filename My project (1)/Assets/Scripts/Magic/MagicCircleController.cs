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

        Transform root = m_MagicCircleRoot != null
            ? m_MagicCircleRoot
            : transform;

        int rankValue = (int)targetRank;

        // 指定ランクまでの魔法陣を再生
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

            // エフェクトごとにGameObjectを生成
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