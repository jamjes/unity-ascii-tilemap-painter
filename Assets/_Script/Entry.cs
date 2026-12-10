using System;
using UnityEngine;
using UnityEngine.Tilemaps;

[Serializable]
public struct Entry
{
    [Tooltip("Label shown in Inspector.")]
    public string Name;
    [Tooltip("Single character in .txt layout file mapped to this tile.")]
    public char Key;
    [Tooltip("TileBase asset painted onto Tilemap for this character.")]
    public TileBase Tile;
}