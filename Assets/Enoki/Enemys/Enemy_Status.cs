using UnityEngine;
using System.Collections.Generic;
//エネミーのステータス
public class Enemy_Status{
    public int HP = 1;
    public int ATK = 1;//主にフリッパーに対しての攻撃力。フリッパーのHPを減らすために使う
    public List<Enemy_Effect> Effects = new List<Enemy_Effect>();//エネミーが保持しているバフデバフ
}