using UnityEngine;
using System.Collections.Generic;

public class Sanu_Mono : MonoBehaviour{ //通常のMonoBehaviourを継承し、オブジェクトを探す関数などをを追加したもの。これを継承することで、通常のMonoBehaviourの機能に加え、フリッパーやマシン、敵などを探す関数を利用できるようになる。
                                        //ひとことでまとめるなら、MonoBehaviourの独自拡張版である。

    //-------------------------------------------------------

    //部屋番号を参照し、それに対応したマシンを取得する Numberはマシンの番号
    public Machine GetMachine_Current()
    {
        List<GameObject> machines = FindMachines();
        foreach (GameObject mch in machines)
        {
            if (mch.GetComponent<Machine>().MachineNumber == StageData().RoomNumber) return mch.GetComponent<Machine>();
        }
        return null;
    }

    public Machine GetMachine(int Number){
        List<GameObject> machines = FindMachines();
        foreach (GameObject mch in machines){
            if (mch.GetComponent<Machine>().MachineNumber == Number) return mch.GetComponent<Machine>();
        }
        return null;
    }
    //GameObject版
    public GameObject GetMachine_O(int Number){
        List<GameObject> machines = FindMachines();
        foreach (GameObject mch in machines)
        {
            if (mch.GetComponent<Machine>().MachineNumber == Number) return mch;
        }
        return null;
    }


    //アウトホールを取得する
    public GameObject GetOutHole(int Number){
        return GetMachine_O(Number).GetComponentInChildren<OutHole>().gameObject;
    }
    public OutHole GetOutHole_C(int Number)
    {
        return GetMachine_O(Number).GetComponentInChildren<OutHole>();
    }

    //部屋番号に対応したフリッパーを取得する (Listなのはひとつのマシン内に複数のフリッパーが存在するため)
    public List<GameObject> GetFlippers(int Number){
        return FindFlippers().FindAll(flp => flp.GetComponent<MachineParts>().GetNumber() == Number);//部屋番号に対応したフリッパーを取得する
    }

    //現在の部屋番号に対応したスプリングを取得する
    public List<GameObject> GetSpring(int Number){
        return FindSprings().FindAll(spr => spr.GetComponent<MachineParts>().GetNumber() == Number);//部屋番号に対応したフリッパーを取得する
    }

    //----------------------------------------------------
    //フロア内から特定のオブジェクトを"すべて"探す関数群。

    public List<GameObject> FindFlippers(){//フリッパーをすべて探す
        List<GameObject> flippers = new List<GameObject>();

        foreach (GameObject flp in GameObject.FindGameObjectsWithTag("Flipper"))
        {
            flippers.Add(flp);
        }
        return flippers;
    }

    public List<GameObject> FindMachines(){//マシン版
        List<GameObject> machines = new List<GameObject>();
        foreach (GameObject mch in GameObject.FindGameObjectsWithTag("Machine"))
        {
            machines.Add(mch);
        }
        return machines;
    }

    public List<Enemy> FindEnemys(){//敵版。出現中のエネミーはすべて現在挑戦中のマシン内にのみ存在するため、
                                        //フロア内の敵をすべて探すことは、現在挑戦中のマシン内の敵をすべて探すことと同義である。

        List<Enemy> enemys = new List<Enemy>();
        foreach (GameObject emy in GameObject.FindGameObjectsWithTag("Enemy")){
            enemys.Add(emy.GetComponent<Enemy>());
        }
        return enemys;
    }

    public GameObject FindPlayer(){//プレイヤー版
        return GameObject.FindWithTag("Player");
    }
    public List<GameObject> FindSubs(){//サブボール版 
        List<GameObject> subs = new List<GameObject>();
        foreach (GameObject sub in GameObject.FindGameObjectsWithTag("PlayerSub"))
        {
            subs.Add(sub);
        }
        return subs;

    }

    public List<GameObject> FindSprings(){//スプリング版。取得するのは本体のEmptyではなくその子オブジェクト (発射用) であることに注意
                                          //本体のEmptyを取得する場合はオーバーライドしたMachineに処理を持たせることを推奨する
        List<GameObject> springs = new List<GameObject>();
        foreach (GameObject spring in GameObject.FindGameObjectsWithTag("Spring"))
        {
            springs.Add(spring);
        }
        return springs;
    }

    //----------------------------------------------------
    //特定のシステム系のオブジェクトを探す関数群。略称として使うことができる。ショートカット(文字数少なくなる)
    //例えばGameManager.Managers.Player_Statusと長ったらしく書く代わりに、PlayerData()と書くことができる。(Sanu_Monoを継承している場合に限る)

    public Options Options_(){
        return GameManager.Managers.Options;
    }
    public DefaultStatus D_Player_Status(){
        return GameManager.Managers.Default_Status;
    }

    public PlayerStatus PlayerData(){
        return GameManager.Managers.Player_Status;
    }
    public CameraController Camera_C(){
        return GameManager.Managers.Camera_Controller;
    }
    public Stage StageData(){//ゲームオブジェクトからステージデータを取得する
        return GameManager.Managers.Stage_Floor;
    }
    public　EnemyDataBase EnemyAllData(){
        return GameManager.Managers.All_Enemys;
    }
}
