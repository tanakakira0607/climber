using UnityEngine;

[CreateAssetMenu(fileName = "Machine_Object", menuName = "Scriptable Objects/Machine_Object")]
public class Machine_Object : ScriptableObject
{
    public GameObject Structure;//マシンの構造体
    public GameObject[] Enemy;//エネミーの出現テーブル
    //public                    //マシンのクリア条件
}
