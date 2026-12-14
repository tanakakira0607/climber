using UnityEngine;

[CreateAssetMenu(fileName = "Clear_Condition", menuName = "Machine/Clear_Condition")]
public class Clear_Conditions : ScriptableObject//一部は通常クラスを使用するように変更する予定
{
    public bool Clear = false;//最終的なフラグ
    [Header("スコアを条件として使用する")]
    [SerializeField] bool Use_Score = false; 
    [SerializeField] int Need_Score = 100;//必要なスコアは
    int F_Score=0;

    public virtual void Score(int Score) {
        
        //if(Clear) return;//一度必要スコアに達したらその後にスコアが下回る値になってもクリアフラグを維持するならアンコメントする
        Debug.Log("Score: "+Score);/* PlayerData().Score; //現在のスコアを取得して判定する*/

        F_Score = Score;
        FinaliCheck();
    }



    [Header("特定の識別番号を持つエネミーを倒す必要があるか")]
    [SerializeField] bool Use_Target;
    [SerializeField] int TargetNumber;
    bool TargetKilled = false;
    [Header("Target がFalse の場合、一定数撃破するとクリア条件を満たす")]
    [Header("Target がFalse かつ 0 の場合、この条件は存在しないものとして扱える")]
    [SerializeField] int NeedKills = 0;

    int Killed = 0;
    public virtual void KilledEnemy(int enemyNumber) {
        Debug.Log(enemyNumber+"：ぐあああぁぁぁぁ"); /*エネミーの死亡時。 Enemy を受け取ることでどの敵が倒れたかを調べることができる。*/
        if (enemyNumber == TargetNumber) TargetKilled = true;
        Killed++;


        FinaliCheck();
    }
    
    
    //クリア条件を満たしているかの最終チェック
    void FinaliCheck(){
        if (F_Score >= Need_Score || !Use_Score){
            //↑スコアが一定量に達している または スコアを条件として使っていない
            if ( ( (Use_Target && TargetKilled) ||!Use_Target) && Killed >= NeedKills)
                //↑ターゲットを撃破 または 特定ターゲットなし かつ 撃破数が必要数以上に達している
                {Clear = true; return; }//クリア判定
        
        }
        Clear = false;//未達成なら false
    }
}
