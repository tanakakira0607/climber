using UnityEngine;

public class Machine : Sanu_Mono{
    [Header("自分の部屋(マシン)番号")]
    public int MachineNumber = 0;//


    [Header("マシン内の地形")]
    [Header("地形データは敵の出現テーブルやマシンのクリア条件を保持しており、ステージロード時に参照する。")]
    [Header("読み込み時にまず地形データをランダムにひとつ読み込み、読み込まれた地形データに含まれる敵の出現テーブルやクリア条件を参照してランダムに決定される。")]
    [SerializeField] Machine_Structure[] MachineStructures;//(ランダム生成を想定して配列にしている)

    [Header("選ばれた マシンの構成")]
    public Machine_Structure Struct;//地形
    [SerializeField] GameObject Terrain;
    public GameObject Enemy_Spawns;//エネミーの出現テーブル
    public Clear_Conditions Clear;


    //[SerializeField] GameObject[] Enemy_Spawns;//マシン内の敵出現テーブル(ランダム生成を想定)
    [Header("以下、Don't Touch")]
    [SerializeField] GameObject NextStages_Gate;//次の部屋に移動するためのゲートをまとめた Emptyオブジェクト。マシンのクリア条件を満たすと開く。
    private void Start(){ 
        CloseNextGate();
        Struct = MachineStructures[Random.Range(0, MachineStructures.Length)];//マシンに登録されている構造からランダムに一つ抽選する
        Terrain = Struct.GetTerrain(); 
        Enemy_Spawns = Struct.GetEnemy_Spawns();
        Clear = Struct.GetClear_Conditions();
        GameObject _Machine = Instantiate(Terrain, transform);_Machine.transform.parent = gameObject.transform;
    }
    public void OpenNextGate(){ NextStages_Gate.gameObject.SetActive(true); }
    public void CloseNextGate() { NextStages_Gate.gameObject.SetActive(false); }

    void ClearCheck(){
        if (Clear.Clear) OpenNextGate();//クリアー・クリアー
        else CloseNextGate();
    }


    //以下、オーバーライド用。クリアや失敗条件など...
    public void breakFlipper() { Clear.BreakFlipper(); ClearCheck(); }
    public void GetScore() { Clear.Score(PlayerData().Score); ClearCheck(); }

    public void Time() { }

    public void KillEnemy(Enemy enemy) { Clear.KilledEnemy(enemy.ED.EnemyNumber); ClearCheck(); }
    //ScriptableObjectにMonoインスタンスを渡すことはできないため、代わりに識別番号を渡している
}
