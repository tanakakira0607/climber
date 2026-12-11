using UnityEngine;

public class Machine : Sanu_Mono{
    [Header("自分の部屋(マシン)番号")]
    public int MachineNumber = 0;//


    [Header("マシン内の地形")]
    [Header("地形データは敵の出現テーブルやマシンのクリア条件を保持しており、ステージロード時に参照する。")]
    [Header("読み込み時にまず地形データをランダムにひとつ読み込み、読み込まれた地形データに含まれる敵の出現テーブルやクリア条件を参照してランダムに決定される。")]
    [SerializeField] GameObject[] Structures;//(ランダム生成を想定して配列にしている)

    //[SerializeField] GameObject[] Enemy_Spawns;//マシン内の敵出現テーブル(ランダム生成を想定)
    [Header("以下、Don't Touch")]
    [SerializeField] GameObject NextStages_Gate;//次の部屋に移動するためのゲートをまとめた Emptyオブジェクト。マシンのクリア条件を満たすと開く。
    private void Start(){ CloseNextGate();}
    public void OpenNextStage(){ NextStages_Gate.gameObject.SetActive(true); }
    public void CloseNextGate() { NextStages_Gate.gameObject.SetActive(false); }

    //以下、オーバーライド用。クリアや失敗条件など...
    public void breakFlipper() { }
    public void GetScore() { }

    public void Time() { }

    public void KillEnemy() { }
}
