using UnityEngine;

[CreateAssetMenu(
    fileName = "MagicData",
    menuName = "Magic/MagicData"
)]

public class MagicData : ScriptableObject
{
    [Header("Šî–{î•ñ")]
    public string m_MagicName;

    public Magic.MagicAttribute m_Attribute;

    public Magic.MagicRank m_Rank;

    [Header("Šî–{«”\")]
    public float Power = 10.0f;

    public float Speed = 5.0f;

    public float Range = 10.0f;

}
