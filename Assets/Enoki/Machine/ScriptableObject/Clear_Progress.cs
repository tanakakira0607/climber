using UnityEngine;

using System.Collections.Generic;
public class Clear_Progress//クリア進捗を保持するためのクラス
{

    public int Need_Score = 0;//必要なスコアは
    int F_Score;//最後に受け取ったスコア
    public virtual void Score(int Score)
    {

        //if(Clear) return;//一度必要スコアに達したらその後にスコアが下回る値になってもクリアフラグを維持するならアンコメントする
       
        Debug.Log("Score: " + Score);/* PlayerData().Score; //現在のスコアを取得して判定する*/

        F_Score = Score;

        FinalCheck();
    }
    bool Check_Score(){
        if(F_Score >= Need_Score)return true;
        return false;
    }


    //-----------------------------------------------------------------------------------------------------
    //特定のターゲットを倒す条件( -1は指定されていないものとして扱う )
    //ターゲットの指定がある場合、その識別番号に対応したエネミーを "必ず" 出現させるようにすること
    public List<Vector2> Need_TargetKills = new List<Vector2>();//各エネミーの ターゲットナンバー( .Number ) と 必要撃破数( .NeedKills )
    List<int> TargetKilled = new List<int>();

    //撃破必要数 ( 0 なら撃破必要数の指定がないものとして扱う
    int Killed = 0;
    public int NeedKills = 0;

    public void SetKillList(List<Vector2> TKDs){
        Need_TargetKills = TKDs;
        for (int i = 0; i < TKDs.Count; i++){
            TargetKilled.Add(0);
        }
    }
    public void KilledEnemy(int enemyNumber)
    {
        Debug.Log(enemyNumber + " Said ぐあああぁぁぁぁ"); /*エネミーの死亡時。 EnemyNumber を受け取ることでどの敵が倒れたかを調べることができる。*/

        if(Need_TargetKills != null){
            for(int i=0;i< Need_TargetKills.Count;i++ ){
                if (Need_TargetKills[i].x == enemyNumber)
                    TargetKilled[i]++;
            }
        }
        
        
        Killed++;

        
        FinalCheck();
    }
    bool Check_Kill(){

        if (Need_TargetKills != null){
            for (int i = 0; i < Need_TargetKills.Count; i++){
                if (!(TargetKilled[i] >= Need_TargetKills[i].y)) 
                    return false;
            }
        }

        if (Killed >= NeedKills) //各ターゲットの必要キル数に達している かつ 任意のエネミーのキル鵜数が必要数に達している
            return true;
        return false;
    }


    //-----------------------------------------------------------------------------------------------------------
    //クリア条件を満たしているかの最終チェック
    public bool Clear = false;//最終的な判定

    /*public virtual*/ void FinalCheck() {
        if ( Check_Score() ) {
            //↑スコアが一定量に達している または スコアを条件として使っていない
            if(Check_Kill())
            //↑ターゲットを 必要数撃破 または 特定ターゲットなし かつ 任意の撃破数が必要数以上に達している
            { Clear = true; return; }//クリア判定

        }
        Clear = false;//未達成なら false
    }
}
