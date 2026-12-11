using UnityEngine;

[CreateAssetMenu(fileName = "Machine_Struct", menuName = "Machine/StructureData")]
public class Machine_Structure : ScriptableObject
{
    public GameObject terrain;//地形
    public GameObject[] EnemySpawns; //エネミーの出現テーブル
    public Clear_Conditions[] clear_conditions; //クリア条件

    public GameObject GetTerrain() { return terrain; }
    public GameObject GetEnemy_Spawns() { return EnemySpawns[Random.Range(0, EnemySpawns.Length)]; }
    public Clear_Conditions GetClear_Conditions() { return clear_conditions[Random.Range(0, clear_conditions.Length)]; }
}
