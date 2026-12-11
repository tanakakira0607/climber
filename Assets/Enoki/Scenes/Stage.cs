using UnityEngine;
using System.Collections.Generic;
public class Stage : Sanu_Mono//フロア内の情報を管理する。
{
    [Header("部屋(マシン)ごとのカメラの位置。部屋の数")]
    [SerializeField] CameraPositionData[] CameraPositions;
    [Header("現在の部屋番号")]
    public int RoomNumber = 0;
    [Header("部屋番号がこの番号に達するとクリアとなる")]
    public int LastStageNumber = 0;
    [Header("部屋ごとの獲得スコア。※初期長さが 0 であることを確認し、長さを変更しないでください")]
    [SerializeField] List<int> Scores;
    [Header("フロア内で獲得した総スコア。表示用")]
    public int FloorScore = 0;
    [Header("フロア内の敵の強化倍率")]
    public float EnemyPowered = 1;

    CameraController CC;

    private void Awake(){
        //このシーンがロードされたときに、GameManager の Stage_Floor にこのスクリプトを持つオブジェクトを登録する
        GameManager.Managers.Stage_Floor = this;
    }
    private void Start() {

        RoomNumber = 0;
        CC = GameObject.Find("Main Camera").GetComponent<CameraController>();
        CC.MoveCamera(CameraPositions[0]);//0には最初のカメラの位置データを入れておく
        for (int i = 0; i < CameraPositions.Length; i++) Scores.Add(0);//部屋の数だけスコアを初期化する
        LastStageNumber = Scores.Count - 1;//部屋数を取得し、最後の部屋番号を設定する
        EnemyPowered = 1;//強化倍率を初期化
        //プレイヤーの初期ステータスを適用する

        //GameObject[] 
        //foreach()
    }
    public void ResetCamera(int StageNum){//カメラをリセット(現在の部屋番号に対応した位置に戻す)
        CC.MoveCamera(CameraPositions[StageNum]);
    }

    public int SumFloorScore() {
        int Sum = 0;
        foreach (int i in Scores) Sum += i;//全部屋のスコアを合計する
        FloorScore = Sum;//表示用
        return Sum;
    }
    public void StageChange(int NextStageNumber){

        if (NextStageNumber == LastStageNumber)
        {
            //ステージクリアし、リザルトを表示(インゲームシーンを時間停止してリザルトシーンを上に重ねるように表示する)
        }
        else{//部屋を移動する
            Scores[RoomNumber] = PlayerData().Score;
            PlayerData().ScoreReset();
            RoomNumber = NextStageNumber;
        }
    }
    //public void StageFinished()
    //{
    //    Scores[RoomNumber] = PlayerState.Score;
    //    FloorScore += PlayerState.Score;
    //    PlayerState.Score = 0;
    //}
}

enum BallState
{
    Normal = 0,//表にある状態
    BackRail = 1,//裏にあり、発射しようとしている状態
}