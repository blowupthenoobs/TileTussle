using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using MapStuff;

[CreateAssetMenu(menuName = "MapItem")]
public class MapItem : ScriptableObject
{
    [SerializeField]
    public Map map = new Map();
    public int treeSpawns;
    public int rockSpawns;
    public List<int> seed = new List<int>();
    public List<string> dialog = new List<string>();
}
