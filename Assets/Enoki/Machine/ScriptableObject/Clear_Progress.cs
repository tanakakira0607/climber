using UnityEngine;

public class Clear_Progress//クリア進捗を保持するためのクラス
{
    public int Need_Score = 0;//必要なスコアは
    int F_Score;
    public virtual void Score(int Score)
    {

        //if(Clear) return;//一度必要スコアに達したらその後にスコアが下回る値になってもクリアフラグを維持するならアンコメントする
       
        Debug.Log("Score: " + Score);/* PlayerData().Score; //現在のスコアを取得して判定する*/

        F_Score = Score;
        FinaliCheck();
    }

    //特定のターゲットを倒す条件( -1は指定されていないものとして扱う )
    //ターゲットの指定がある場合、その識別番号に対応したエネミーを "必ず" 出現させるようにすること
    public int TargetNumber = -1;
    public bool TargetKilled = false;
    //撃破必要数 ( 0 なら撃破必要数の指定がないものとして扱う
    int Killed = 0;
    public int NeedKills = 0;
    public virtual void KilledEnemy(int enemyNumber)
    {
        Debug.Log(enemyNumber + "：ぐあああぁぁぁぁ"); /*エネミーの死亡時。 Enemy を受け取ることでどの敵が倒れたかを調べることができる。*/
        if (enemyNumber == TargetNumber) TargetKilled = true;
        Killed++;


        FinaliCheck();
    }



    //クリア条件を満たしているかの最終チェック
    public bool Clear = false;//最終的なフラグ

    public virtual void FinaliCheck() {
        if (F_Score >= Need_Score ) {
            //↑スコアが一定量に達している または スコアを条件として使っていない
            if ((TargetKilled || TargetNumber <= -1) && Killed >= NeedKills)
            //↑ターゲットを撃破 または 特定ターゲットなし かつ 撃破数が必要数以上に達している
            { Clear = true; return; }//クリア判定

        }
        Clear = false;//未達成なら false
    }
}
