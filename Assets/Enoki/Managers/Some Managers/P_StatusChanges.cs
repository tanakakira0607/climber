using UnityEngine;

public class P_StatusChanges//プレイヤーのパワーアップを適用時に、どのステータスがどれだけ変化するかを定義する
{
    int P_HP;   //HP
    int P_ATK;//攻撃力
    float P_XPBoost;//経験値獲得倍率
    float P_ScoreBoost;//スコア獲得倍率
    float P_OverScoreLoss;//敵をオーバーキルした場合、超過した分のダメージによるスコアが減少する割合。(EnemyStatus.GetDamageを参照)

}
