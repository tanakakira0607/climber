using UnityEngine;

[CreateAssetMenu(fileName = "Clear_Condition", menuName = "Machine/Clear_Condition")]
public class Clear_Conditions : ScriptableObject
{
    public bool Clear = false;


    public virtual void BreakFlipper() {/* フリッパーが壊れた時*/ }

    public virtual void Score() {/* PlayerData().Score; //現在のスコアを取得して判定する*/}

    public virtual void KilledEnemy(int enemyNumber) { /*エネミーの死亡時。 Enemy を受け取ることでどの敵が倒れたかを調べることができる。*/}
}
