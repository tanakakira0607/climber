using UnityEngine;
using System.Collections.Generic;
public class Machine : Sanu_Mono{
    [Header("自分の部屋(マシン)番号")]
    public int MachineNumber = 0;//
    [Header("このマシンではフリッパーが壊れたことはあるか")]
    public bool BrokeFlipper = false;

    [Header("マシン内の地形")]
    [Header("地形データは敵の出現を保持しており、ステージロード時に参照する。")]
    [Header("読み込み時にまず地形データをランダムにひとつ読み込み、読み込まれた地形データに含まれる敵の出現テーブルを参照してランダムに決定される。")]
    [SerializeField] Machine_Structure[] MachineStructures;//(ランダム生成を想定して配列にしている)

    [Header("クリア条件")]
    public Clear_Conditions[] clear_conditions; //汎用的なクリア条件
    Clear_Progress Progress = new Clear_Progress();//クリア進捗を管理するクラス


    //public List<GameOver_Conditions> GameOverCons;//汎用的なゲームオーバー条件(検討中

    //public Clear_Conditions_inherent Clear_CI;//固有のクリア条件//オーバーライドすればいっか
    
    /*
    [Header("クリア条件をひとつだけにする？")]
    [Header("-True にした場合、ランダムにひとつ選ばれる")]
    [Header("-False にした場合、すべて適用される")]
    [SerializeField] bool Single_ClearCondition = true;
    */


    //[SerializeField] GameObject[] Enemy_Spawns;//マシン内の敵出現テーブル(ランダム生成を想定)
    [Header("以下、Don't Touch")]
    [SerializeField] GameObject NextStages_Gate;//次の部屋に移動するためのゲートをまとめた Emptyオブジェクト。マシンのクリア条件を満たすと開く。
    
    [Header("選ばれた マシンの構成")]
    public Machine_Structure Struct;//地形
    [SerializeField] GameObject Terrain;
    public GameObject Enemy_Spawns;//エネミーの出現テーブル
    

    [Header("選ばれたクリア条件")]
    public Clear_Conditions ClearCons;//選ばれたクリア条件

    [Header("選ばれたエネミースポーン")]
    [SerializeField]GameObject _Spawns;
    EnemySpawns Spawn;

    private void Start(){
        if (NextStages_Gate == null) { Debug.LogError(MachineNumber + "：次のステージへ進むためのゲートがマシン内に存在していません"); return; }

        if (MachineStructures == null) { Debug.LogError(MachineNumber+"：マシン構成が一つも含まれていません");return; }


        CloseNextGate();
        Struct = MachineStructures[Random.Range(0, MachineStructures.Length)];//マシンに登録されている構造からランダムに一つ抽選する
        if (Struct.terrain == null) { Debug.LogError(MachineNumber+"：マシン構成内に地形データが含まれていません");return; }
        Terrain = Struct.GetTerrain();
        if (Struct.EnemySpawns == null) { Debug.LogError(MachineNumber + "：マシン構成内にエネミースポーンが含まれていません"); return; }
        Enemy_Spawns = Struct.GetEnemy_Spawns();


        if (clear_conditions == null) { Debug.LogError(MachineNumber + "：クリア条件が含まれていません"); return; }
        ClearCons = clear_conditions[Random.Range(0,clear_conditions.Length)];

        if(ClearCons.Use_Score)Progress.Need_Score = ClearCons.Need_Score;//必要スコアを適用
        if (ClearCons.Use_Target){
            Progress.SetKillList(ClearCons.Need_TargetKills);//ターゲットとその必要キル数決定
        }
        if(ClearCons.Use_Kills)Progress.NeedKills = ClearCons.Need_Kills;//必要キル数(任意)

        
        GameObject _Machine = Instantiate(Terrain); _Machine.transform.parent = gameObject.transform;
        _Machine.transform.position = gameObject.transform.position;//地形を生成して位置を修正する

        _Spawns = Instantiate(Enemy_Spawns);_Spawns.transform.parent = gameObject.transform;
        _Spawns.transform.position = gameObject.transform.position;
        Spawn = _Spawns.GetComponent<EnemySpawns>();


        if(MachineNumber == 0)GetOutHole_C(0).ReSpawn(FindPlayer());//もし自分が最初のマシンならボールを初期地点へ移動させる
    }


    public void StartStage(){//自ステージが開始時、エネミースポーンの起動などを行う
        Spawn.SpawnActive = true;
    }


    public void OpenNextGate(){ NextStages_Gate.gameObject.SetActive(true); }//ゲートを開ける
    public void CloseNextGate() { NextStages_Gate.gameObject.SetActive(false); }//ゲートを閉じる
    

    void ClearCheck(){
        if (Progress.Clear) { OpenNextGate(); }//クリアー・クリアー
        else CloseNextGate();
        BrokeFlipper = true;
    }


    //以下、クリアや失敗条件などに関する変化
    public void breakFlipper() { //フリッパーが壊れた時（条件にフリッパーの生存が含まれるならゲームオーバーになる）
        BrokeFlipper = true;
        //ClearCons.ForEach(Clear => { 
        //    Clear.BreakFlipper();
        //});  ClearCheck();

    }
    public void GetScore() { //スコアを獲得時
        Progress.Score(PlayerData().Score);
        ClearCheck();
    }

    public void Time() { }

    public void KillEnemy(Enemy enemy) {
        Progress.KilledEnemy(enemy.ED.EnemyNumber);
        ClearCheck();
    }//特定のエネミー（ボスとか）を倒したか、または指定数倒したかを判定するのに使う
    //ScriptableObjectにMonoインスタンスを渡すことはできないため、代わりに識別番号を渡している


    
}
