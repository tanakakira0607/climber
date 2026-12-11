using UnityEngine;
/*
public static class PersistentRegistry//ゲームマネジャーのインスタンスを保持するためのクラス
{
    public static GameManager Current { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => Current = null;//Awake()が呼ばれる前に、ゲームマネジャーのインスタンスをリセットし、各マネジャーのAwake()が呼ばれる前に、
                                                         //ゲームマネジャーのインスタンスをリセットすることで、シーンの再読み込み時に古いインスタンスが残らないようにする。
                                                         //その後、各マネジャーはAwake()で対応するセーブデータファイルを読み込む (ファイルが存在しない場合は自動的に新規作成)
                                                         

    public static void Register(GameManager managers) => Current = managers;

    public static void Unregister(GameManager managers){
        if (Current == managers) Current = null;
    }
}

*/