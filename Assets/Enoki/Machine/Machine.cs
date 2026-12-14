using UnityEngine;
using System.Collections.Generic;
public class Machine : Sanu_Mono{
    [Header("自分の部屋(マシン)番号")]
    public int MachineNumber = 0;//
    [Header("このマシンではフリッパーが壊れたことはないか")]
    public bool BrokeFlipper = false;

    [Header("マシン内の地形")]
    [Header("地形データは敵の出現テーブルやマシンのクリア条件を保持しており、ステージロード時に参照する。")]
    [Header("読み込み時にまず地形データをランダムにひとつ読み込み、読み込まれた地形データに含まれる敵の出現テーブルやクリア条件を参照してランダムに決定される。")]
    [SerializeField] Machine_Structure[] MachineStructures;//(ランダム生成を想定して配列にしている)

    [Header("選ばれた マシンの構成")]
    public Machine_Structure Struct;//地形
    [SerializeField] GameObject Terrain;
    public GameObject Enemy_Spawns;//エネミーの出現テーブル
    public List<Clear_Conditions> ClearCons;//汎用的なクリア条件
    //public List<GameOver_Conditions> GameOverCons;//ゲームオーバー条件(検討中

    //public Clear_Conditions_inherent Clear_CI;//固有のクリア条件//オーバーライドすればいっか
    
    [Header("クリア条件をひとつだけにする？")]
    [Header("-True にした場合、ランダムにひとつ選ばれる")]
    [Header("-False にした場合、すべて適用される")]
    [SerializeField] bool Single_ClearCondition = true;

    //[SerializeField] GameObject[] Enemy_Spawns;//マシン内の敵出現テーブル(ランダム生成を想定)
    [Header("以下、Don't Touch")]
    [SerializeField] GameObject NextStages_Gate;//次の部屋に移動するためのゲートをまとめた Emptyオブジェクト。マシンのクリア条件を満たすと開く。
    private void Start(){
        CloseNextGate();
        Struct = MachineStructures[Random.Range(0, MachineStructures.Length)];//マシンに登録されている構造からランダムに一つ抽選する
        Terrain = Struct.GetTerrain(); 
        Enemy_Spawns = Struct.GetEnemy_Spawns();

        ClearCons = new List<Clear_Conditions>();
        if(Single_ClearCondition) ClearCons.Add(Struct.GetClear_Conditions_Single());
        else ClearCons = Struct.GetClear_Conditions();

        GameObject _Machine = Instantiate(Terrain, transform); _Machine.transform.parent = gameObject.transform;
    }
    public void OpenNextGate(){ NextStages_Gate.gameObject.SetActive(true); }
    public void CloseNextGate() { NextStages_Gate.gameObject.SetActive(false); }

    void ClearCheck(){
        if (ClearCons.TrueForAll(flag => flag.Clear)) { OpenNextGate(); }//クリアー・クリアー
        else CloseNextGate();
        BrokeFlipper = true;
    }


    //以下、クリアや失敗条件などに関する変化
    public void breakFlipper() { //フリッパーが壊れた時（条件にフリッパーの生存が含まれるならゲームオーバーになる）
        //ClearCons.ForEach(Clear => { 
        //    Clear.BreakFlipper();
        //});  ClearCheck();

    }
    public void GetScore() { //スコアを獲得時
        ClearCons.ForEach(Clear => { 
            Clear.Score(PlayerData().Score); 
        }); ClearCheck();
    }

    public void Time() { }

    public void KillEnemy(Enemy enemy) {
        ClearCons.ForEach(Clear =>{
            Clear.KilledEnemy(enemy.ED.EnemyNumber); ClearCheck();
        });
    }//特定のエネミー（ボスとか）を倒したか、または指定数倒したかを判定するのに使う
    //ScriptableObjectにMonoインスタンスを渡すことはできないため、代わりに識別番号を渡している



}
