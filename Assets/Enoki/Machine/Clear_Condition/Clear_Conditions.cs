using UnityEngine;
using System.Collections.Generic;
[CreateAssetMenu(fileName = "Clear_Condition", menuName = "Machine/Clear_Condition")]
public class Clear_Conditions : ScriptableObject{
    
    [Header("スコアを条件として使用するか")]
    public bool Use_Score = false;
    public int Need_Score = 0;//必要なスコアは


    [Header("Target がFalse かつ 0 の場合、撃破に関する条件は存在しないものとして扱える")]
    public bool Use_Target;
    [Header("｜－ 特定の識別番号を持つエネミーを倒す必要があるか")]
    [Header("      -1 なら指定なしとして扱う")]
    [Header("      各ターゲットを何体倒す必要があるか( 0、指定なしなら 1 として扱う)")]
    [Header("      X は 識別番号。 Y は必要撃破数を入力すること")]

    public List<Vector2> Need_TargetKills;
    
    [Header("｜－ 一定数撃破するとクリア条件を満たす。0 なら数を指定していないものとする")]
    public bool Use_Kills;
    public int Need_Kills = 0;

}