// Pengu 상태 공통 베이스. 상태기계는 Enemy 타입으로 공유하므로,
// Pengu 전용 멤버(패턴 상태, 패턴 수치)에 접근할 수 있도록 Pengu 타입 참조를 따로 보관한다.
public abstract class PenguState : EnemyState
{
    protected readonly Pengu pengu;

    protected PenguState(Pengu owner, StateMachine<Enemy> stateMachine)
        : base(owner, stateMachine)
    {
        pengu = owner;
    }
}
