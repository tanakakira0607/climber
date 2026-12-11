using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PlayerStatus :Manager{//デフォルトステータス、フロア内で獲得したパワーアップなどを適用する
    public int Life = 1;//残りボールの数。残機
    public int ATK;//攻撃力

    public int XP;//収集した経験値
    public float XPBoost = 1;//経験値獲得倍率
    public int PlayerLevel = 1;//レベル

    public int Score = 0;//獲得スコア
    public float ScoreBoost = 1;//スコア獲得倍率
    public float OverScoreLoss = 1;//敵をオーバーキルした場合、超過した分のダメージによるスコアが減少する。(EnemyStatus.GetDamageを参照)

    public List<PowerUpCard> GotPowerUps = new List<PowerUpCard>();

    public List<Player_Effect> PlayerEffect;

    /*
    [Header("以下、インスペクターでの表示用")]
    [Header("プレイヤーのパラメータ")]
    
    //ヒエラルキーで表示用
    [SerializeField] int Left_Life = 0;
    [SerializeField] int Attack_Power = 0;
    [SerializeField] int Collected_XP = 0;
    [SerializeField] float XP_Boost = 0;
    [SerializeField] int Player_Level = 0;
    [SerializeField] int Got_Score = 0;
    [SerializeField] float Score_Boost = 0;
    [SerializeField] float Over_Score_Loss = 0;
    [SerializeField] List<PowerUpCard> Got_Power_Ups = new List<PowerUpCard>();//獲得履歴としても利用可能
    

    private void Update()
    {
        Left_Life = Life;
        Attack_Power = ATK;
        Collected_XP = XP;
        XP_Boost = XPBoost;
        Player_Level = PlayerLevel;
        Got_Score = Score;
        Score_Boost = ScoreBoost;
        Over_Score_Loss = OverScoreLoss;
        Got_Power_Ups = GotPowerUps;
    }
    */

    public void ApplyDefaultStatus(){
        Life = 3 + D_Player_Status().LifeLv;
        ATK = 10 + D_Player_Status().ATKLv * 2;
        XPBoost = 1 + D_Player_Status().XPBoostLv * 0.4f;
        ScoreBoost = 1 + D_Player_Status().ScoreBoostLv * 0.05f;
        OverScoreLoss = 1 - D_Player_Status().OverScoreBoostLv * 0.1f;

        //プレイヤー初期レベル分だけレベルアップ
        Debug.Log("初期ステータス適用完了");
    }

    //public static List<PowerUpCard> GetPowerUps()

    private void Start(){
        StatusChange();
    }
    //public static void StatusChangeTrigger(){ PS.GetComponent<PlayerStatus>().StatusChange(); }
    public void StatusChange() {//ステータス更新の処理 
        ApplyDefaultStatus();

        List<PowerUpCard> Counted_PowerUps_=new List<PowerUpCard>();//ステータス基礎値上昇系パワーアップを適用する一連の処理
        foreach (PowerUpCard PUC in GotPowerUps)//種類を記録する
        {
            if (!Counted_PowerUps_.Contains(PUC)) Counted_PowerUps_.Add(PUC);
        }
        foreach (PowerUpCard T_PUC in Counted_PowerUps_)//各種類のパワーアップを 持ってる数 = レベル で適用する
        {
            int Level = 0;
            foreach (PowerUpCard PUC in GotPowerUps)
            {
                if(PUC==T_PUC)Level++;
            }
            T_PUC.Status(Level);
        }

        foreach (Player_Effect PF in PlayerEffect)//各バフやデバフを適用する
        {
            PF.Status();
        }
    }

    public void ScoreReset(){
        Score = 0;
    }
    public void GetScore(int GetScore){
        Score += (int)(GetScore * ScoreBoost);
    }

    public void LifeDown(){
        Life--;
    }
    public void GetXP(){
        /*
        if(XP > "NeedXP") {
            XP-=NeedXP;
            LevelUp(0);
        }
        */
    }

    public void LevelUp(LevelUpType Pattern){//経験値収集以外でレベルが上がるパターンを想定
        PlayerLevel++;
    }

    
}

public enum LevelUpType{
    XP=0,//経験値によるレベルアップ
    LevelUpper =10//直接レベルを上げるアイテム
}