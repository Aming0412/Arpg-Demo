public class EliteEnemyController : EnemyController
{
    public override void GetHit(AttackBoxSettings atkBox)
    {
        base.GetHit(atkBox);
    }

    public override void Weak()
    {
        base.Weak();
    }

    // public override void Execute()
    // {
    //     base.Execute();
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
