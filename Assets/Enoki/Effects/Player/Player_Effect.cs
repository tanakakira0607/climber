using UnityEngine;

public class Player_Effect : Effect_Base
{
    [SerializeField] bool IsStatusEffect;
    private void Start()
    {
    //    if(IsStatusEffect) PlayerStatus.StatusChange();
    }
    public virtual void Status(PlayerStatus PS) { }//ステータス変化系

    public virtual void Attack() { }//攻撃命中時

    public virtual void GetAttack() { }//ボールが敵の攻撃判定に触れた時 (残機は減らず、代わりにボールに何かしらの影響を与える)

    public override void TimeUpEffect()
    {
        //if (IsStatusEffect) PlayerStatus.StatusChange();
        base.TimeUpEffect();
    }
}