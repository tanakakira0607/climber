using UnityEngine;

public class Enemy : Sanu_Mono
{
    [SerializeField]public EnemyData ED;//適用するエネミーデータ(個体の
    public Enemy_Status Status = new Enemy_Status();

    private void Start(){//後に召喚直後に適用する処理に差し替える予定。現状はステージロード時に適用する
        GetStatus();
    }
    public void GetStatus(){
        Status.HP = (int)(ED.GetDefaultHP() * StageData().EnemyPowered);
        Status.ATK = (int)(ED.GetDefaultATK() * StageData().EnemyPowered);
    }
    public void Death(){//オーバーライド用。このまま使う場合は消滅するのみである
        GetMachine(StageData().RoomNumber).KillEnemy(this);
        Destroy(gameObject);
    }
    public void Enemy_Clear() { Destroy(gameObject); }//エネミーを死亡判定を出さずに消す
    
    public void GetDamage(int Damage)
    {
        if (Status.HP <= 0) return;//撃破演出中の攻撃ヒット対策(撃破してもしばらく当たり判定を残しながら留まるエネミー用)
        int DamagedHP = Status.HP - Damage;
        if (DamagedHP <= 0)
        {
            PlayerData().GetScore(ED.KillScore + (int)(ED.HitScore * GetKillScore(Damage)));
            Status.HP = 0;
            Death();
        }
        else
        {
            PlayerData().GetScore((int)(ED.HitScore * Damage));//ED.HitScoreはエネミーを攻撃したときに得られるスコアの倍率
            Status.HP -= Damage;
        }
    }

    int GetKillScore(int Damage)//撃破時のスコア計算。エネミーのキルスコアと残り HP 分に超過した分のダメージを足したスコアを獲得する
    {
        int OverDamageValue = Damage - Status.HP;

        return Status.HP + (int)(OverDamageValue * PlayerData().OverScoreLoss);
        
    }
}
