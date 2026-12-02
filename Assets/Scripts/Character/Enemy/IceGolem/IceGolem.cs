// IceGolem(아이스골렘) 보스. 지금은 Idle 상태만 있는 뼈대다.
// 패턴(이동·공격 등)과 사망 모션은 아직 정해지지 않았다. 정해지면 고유 상태를 IceGolem/States/에 만들고
// CreateStates(먼저 base.CreateStates() 호출)와 ChangeToNextPattern에서 연결한다.
// 애니메이터 컨트롤러에 Dead 상태가 없어, 체력을 모두 잃으면 사망 애니메이션이 끝났다는 알림이 나오지 않는다. (KO 연출이 끝나지 않는다)
public class IceGolem : Enemy
{
    // Idle 시간이 끝났을 때 호출된다. 아직 고를 패턴이 없어 아무것도 하지 않고 Idle을 유지한다.
    public override void ChangeToNextPattern()
    {
    }
}
