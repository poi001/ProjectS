// DinoRex(다이노렉스) 보스. 지금은 Idle과 임시 사망(Dead)만 있는 뼈대다.
// 패턴(이동·공격·스킬 등)은 아직 정해지지 않았다. 정해지면 고유 상태를 DinoRex/States/에 만들고
// CreateStates(먼저 base.CreateStates() 호출)와 ChangeToNextPattern에서 연결한다.
// 사망은 공통 사망 상태(EnemyDeadState)가 컨트롤러의 Dead를 재생한다. 사망 시트가 없어 피격 그림을 거꾸로 재생하는 임시 클립을 쓴다.
public class DinoRex : Enemy
{
    // Idle 시간이 끝났을 때 호출된다. 아직 고를 패턴이 없어 아무것도 하지 않고 Idle을 유지한다.
    public override void ChangeToNextPattern()
    {
    }
}
