// Slime(슬라임) 계열 보스의 공통 베이스. 같은 그림(Slime 시트)을 색만 바꿔 쓰는 슬라임들이 상속한다. (BlueSlime, GreenSlime, OrangeSlime)
// 지금은 Idle 상태만 있는 뼈대다. 패턴(이동·점프·공격 등)과 사망 모션은 아직 정해지지 않았다.
// 계열 공통 모션의 상태와 수치는 여기에 두고(공통 상태는 Slime/States/), 보스마다 다른 스킬·기믹은 각 자식 클래스에 만든다.
// 상태를 추가할 때는 CreateStates(먼저 base.CreateStates() 호출)와 ChangeToNextPattern에서 연결한다.
// 애니메이터 컨트롤러에 Dead 상태가 없어, 체력을 모두 잃으면 사망 애니메이션이 끝났다는 알림이 나오지 않는다. (KO 연출이 끝나지 않는다)
public abstract class Slime : Enemy
{
    // Idle 시간이 끝났을 때 호출된다. 아직 고를 패턴이 없어 아무것도 하지 않고 Idle을 유지한다.
    public override void ChangeToNextPattern()
    {
    }
}
