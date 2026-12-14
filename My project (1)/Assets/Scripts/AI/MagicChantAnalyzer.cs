
using UnityEngine;

/// <summary>
/// 詠唱文を解析して魔法生成プランを作成するクラス
/// </summary>
public class MagicChantAnalyzer
{
    /// <summary>
    /// 詠唱文から魔法生成プランを作成
    /// </summary>
    public MagicGenerationPlan Analyze(
        string chant,
        MagicPartDatabase database)
    {
        MagicGenerationPlan plan = new MagicGenerationPlan();

        if (string.IsNullOrWhiteSpace(chant))
        {
            Debug.LogWarning("詠唱文が空です。");
            return plan;
        }

        if (database == null)
        {
            Debug.LogError("MagicPartDatabaseが設定されていません。");
            return plan;
        }

        string partId = SelectPartId(chant);

        if (string.IsNullOrEmpty(partId))
        {
            Debug.LogWarning(
                $"詠唱文から魔法パーツを判定できませんでした。詠唱: {chant}"
            );
            return plan;
        }

        if (!ContainsPart(database, partId))
        {
            Debug.LogWarning(
                $"魔法パーツがデータベースに登録されていません。ID: {partId}"
            );
            return plan;
        }

        MagicPartInstruction instruction =
            new MagicPartInstruction();

        instruction.m_PartId = partId;
        instruction.m_ActivationTiming =
            MagicGenerationPlan.MagicPartActivationTiming.OnCast;

        plan.m_Parts.Add(instruction);

        Debug.Log($"詠唱解析完了：{chant} → {partId}");

        return plan;
    }

    /// <summary>
    /// 詠唱文から使用するパーツIDを選択
    /// </summary>
    private string SelectPartId(string chant)
    {
        // 火の粒・火の粉はFire_Particleを優先
        if (chant.Contains("火の粒") ||
            chant.Contains("火の粉") ||
            chant.Contains("火花"))
        {
            return "Fire_Particle";
        }

        // 炎・火を表す詠唱
        if (chant.Contains("炎") ||
            chant.Contains("火"))
        {
            return "Fire_Main";
        }

        return null;
    }

    /// <summary>
    /// データベースに指定パーツが存在するか確認
    /// </summary>
    private bool ContainsPart(
        MagicPartDatabase database,
        string partId)
    {
        foreach (MagicPartGroup group in database.Groups)
        {
            if (group == null || group.m_Parts == null)
                continue;

            foreach (MagicPartData part in group.m_Parts)
            {
                if (part != null && part.m_PartId == partId)
                    return true;
            }
        }

        return false;
    }
}
