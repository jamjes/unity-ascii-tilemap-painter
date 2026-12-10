using UnityEngine;

[CreateAssetMenu(menuName = "TilemapPainter/Create Config")]
public class TilePaletteConfig : ScriptableObject
{
    [Tooltip("Character to tile mappings")]
    public Entry[] Entries;
}