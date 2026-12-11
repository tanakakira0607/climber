using UnityEngine;


public class DefaultStatus :Manager//プレイヤーの初期ステータス等マネジャー
{
    [Header("数値はレベルを表すものとする")]
    public int LifeLv = 0;
    public int ATKLv = 0;
    public int ScoreBoostLv = 0;
    public int XPBoostLv = 0;
    public int OverScoreBoostLv = 0;


    /*
    [Header("以下、表示用")]
    [Header("初期ステータス強化レベル")]
    [SerializeField] int LifeLevel = 0;
    [SerializeField] int ATKLevel = 0;
    [SerializeField] int Score_BoostLevel = 0;
    [SerializeField] int XP_BoostLevel = 0;
    [SerializeField] int OverScoreLossCut_Level = 0;
    private void Update()
    {
        LifeLevel = LifeLv;
        ATKLevel = ATKLv;
        Score_BoostLevel = ScoreBoostLv;
        XP_BoostLevel = XPBoostLv;
        OverScoreLossCut_Level =OverScoreBoostLv ;
    }
    */

    private void Awake()
    {
        
    }


}
