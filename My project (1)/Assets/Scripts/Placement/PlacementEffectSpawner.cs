
using UnityEngine;
using Effekseer;

/// <summary>
/// 配置位置にEffekseerエフェクトを生成する
/// </summary>
public static class PlacementEffectSpawner
{
    /// <summary>
    /// 指定した位置にエフェクトを生成・再生する
    /// </summary>
    public static EffekseerEmitter Spawn(
        EffekseerEffectAsset effect,
        PlacementPoint point,
        Transform parent,
        float scale,
        float playSpeed,
        string objectName)
    {
        // エフェクトの設定確認
        if (effect == null)
        {
            Debug.LogError("エフェクトが設定されていません。");
            return null;
        }

        // Effekseerの初期化確認
        if (!EffekseerSystem.IsValid)
        {
            Debug.LogWarning(
                "EffekseerSystemが初期化されていません。"
            );
            return null;
        }

        // エフェクト用オブジェクト生成
        GameObject effectObject =
            new GameObject(objectName);

        // 親を設定
        if (parent != null)
        {
            effectObject.transform.SetParent(parent, false);
        }

        // 配置位置と回転を設定
        effectObject.transform.SetPositionAndRotation(
            point.Position,
            point.Rotation
        );

        // スケール設定
        effectObject.transform.localScale =
            Vector3.one * scale;

        // EffekseerEmitterを追加
        EffekseerEmitter emitter =
            effectObject.AddComponent<EffekseerEmitter>();

        emitter.EmitterScale =
            EffekseerEmitterScale.Local;

        emitter.speed = playSpeed;

        // エフェクト再生
        emitter.Play(effect);

        return emitter;
    }
}
