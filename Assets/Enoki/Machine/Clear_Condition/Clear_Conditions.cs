using UnityEngine;

[CreateAssetMenu(fileName = "Clear_Condition", menuName = "Machine/Clear_Condition")]
public class Clear_Conditions : ScriptableObject{
    
    [Header("スコアを条件として使用するか")]
    public bool Use_Score = false;
    public int Need_Score = 0;//必要なスコアは

    [Header("Target がFalse かつ 0 の場合、撃破に関する条件は存在しないものとして扱える")]
    [Header("｜")]
    [Header("｜－ 特定の識別番号を持つエネミーを倒す必要があるか")]
    [Header("      -1 なら指定なしとして扱う")]
    public bool Use_Target;
    public int TargetNumber = -1;


    [Header("｜－ 一定数撃破するとクリア条件を満たす。0 なら数を指定していないものとする")]    
    public int NeedKills = 0;
}