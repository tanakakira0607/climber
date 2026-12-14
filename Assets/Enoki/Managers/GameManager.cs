using UnityEngine;
using System.IO;

public sealed class GameManager : MonoBehaviour//これはオーバーライド元用クラスではない。様々なマネジャーをまとめるクラス
{
    public static GameManager Managers { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]//
    private static void ResetStatics() => Managers = null;//

    [Header("※ Mainシーンを絶対に閉じないでください")]
    [Header("")]
    [Header("設定関連")]
    [SerializeField] Options options;

    [Header("プレイヤーのセーブデータファイル (初期ステータス育成)")]
    [SerializeField] DefaultStatus defaultStatus;

    [Header("プレイヤーの現在のステータス")]
    [SerializeField] PlayerStatus playerStatus;

    [Header("カメラ")]
    [SerializeField] CameraController cameracontroller;

    /*
    [Header("現在プレイ中のフロア")]
    [SerializeField] Stage stage;
    */


    public Options Options => options;                  //PersistentRegistry.Current.Options でどこからでもアクセスできる
    public DefaultStatus Default_Status => defaultStatus;//PersistentRegistry.Current.Default_Status でどこからでもアクセスできる
    public PlayerStatus Player_Status => playerStatus;//PersistentRegistry.Current.Player_Status でどこからでもアクセスできる

    public CameraController Camera_Controller => cameracontroller;

    [Header("すべてのエネミーのデータ")]
    public EnemyDataBase All_Enemys{ get; private set; }

    //Stageは現在プレイ中のフロアを管理するマネジャーである(途中で保持するフロアを切り替えることもあるため、シングルトン化せずに、GameManagerのプロパティとして保持する)
    [Header("現在プレイ中のフロア (のマネジャー)")]
    public Stage Stage_Floor;

    //Q.最初からpublicではなく、Privateからpublicにするのはなぜ？A.最初からpublicにしてしまうと、他のスクリプトからアクセスできてしまい、意図しない値の変更が起こる可能性があるため。
    //
    private void Awake(){//どこからでもアクセスできるようにするため、Awake()でManagersに自身を代入する
        Managers = this;
    }
}
