using UnityEngine;
using System.Collections.Generic;
[CreateAssetMenu(fileName = "Machine_Struct", menuName = "Machine/StructureData")]
public class Machine_Structure : ScriptableObject
{
    public GameObject terrain;//地形
    public GameObject[] EnemySpawns; //エネミーの出現
    
    

    public GameObject GetTerrain() { return terrain; }
    public GameObject GetEnemy_Spawns() { return EnemySpawns[Random.Range(0, EnemySpawns.Length)]; }

}
