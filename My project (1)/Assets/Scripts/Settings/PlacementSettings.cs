
using UnityEngine;

[CreateAssetMenu(
    fileName = "PlacementSettings",
    menuName = "Magic/PlacementSettings"
)]
public class PlacementSettings : ScriptableObject
{
    [Header("îzíuê›íË")]
    public PlacementData m_PlacementData =
        new PlacementData();
}

