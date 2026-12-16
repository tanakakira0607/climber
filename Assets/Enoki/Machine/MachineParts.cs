using UnityEngine;
using System.Collections.Generic;
public class MachineParts : Sanu_Mono
{
    public int GetNumber(){
        return GetComponentInParent<Machine>().MachineNumber;//自分が属するマシンのナンバーを取得する
    }
    public GameObject P_GetMachine(){
        return GetComponentInParent<Machine>().gameObject;//自分が属するマシンのゲームオブジェクトを取得する
    }
    public Machine P_GetMachineC(){
        return GetComponentInParent<Machine>();//自分が属するマシンのコンポーネントを取得する
    }
}
