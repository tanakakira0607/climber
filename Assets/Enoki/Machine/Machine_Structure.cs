using UnityEngine;
using System.Collections.Generic;
[CreateAssetMenu(fileName = "Machine_Struct", menuName = "Machine/StructureData")]
public class Machine_Structure : ScriptableObject
{
    public GameObject terrain;//地形
    public GameObject[] EnemySpawns; //エネミーの出現テーブル
    
    public List<Clear_Conditions> clear_conditions; //クリア条件

    public GameObject GetTerrain() { return terrain; }
    public GameObject GetEnemy_Spawns() { return EnemySpawns[Random.Range(0, EnemySpawns.Length)]; }
    public Clear_Conditions GetClear_Conditions_Single() { return clear_conditions[Random.Range(0, clear_conditions.Count)]; }//ひとつの条件を取得する

    public List<Clear_Conditions> GetClear_Conditions() { return clear_conditions; }//複数の条件をすべて取得する

}
