public class BossEnemyController : EnemyController
{
    public override void GetHit(AttackBoxSettings atkBox)
    {
        base.GetHit(atkBox);
    }

    // public override void Death()
    // {
    //     base.Death();
    // }

    public override void Parry()
    {
        base.Parry();
    }

    protected override void OnAnimationPlayEnd()
    {
        base.OnAnimationPlayEnd();
    }
}
