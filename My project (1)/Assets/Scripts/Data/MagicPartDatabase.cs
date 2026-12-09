using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 属性ごとの魔法パーツグループ
/// </summary>
[System.Serializable]
public class MagicPartGroup
{
    [Header("魔法属性")]
    public Magic.MagicAttribute m_Attribute;

    [Header("登録パーツ")]
    public List<MagicPartData> m_Parts
        = new List<MagicPartData>();
}

/// <summary>
/// 全魔法パーツを属性ごとに管理するデータベース
/// </summary>
[CreateAssetMenu(
    fileName = "MagicPartDatabase",
    menuName = "Magic/MagicPartDatabase"
)]
public class MagicPartDatabase : ScriptableObject
{
    [Header("属性別パーツ")]
    [SerializeField]
    private List<MagicPartGroup> m_Groups
        = new List<MagicPartGroup>();

    // 登録されている属性グループを取得
    public IReadOnlyList<MagicPartGroup> Groups => m_Groups;
}