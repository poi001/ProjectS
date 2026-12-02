// Slime 계열(BlueSlime, GreenSlime, OrangeSlime) 공용 애니메이션. 컨트롤러의 고유 상태 이름(해시)을 담당한다. 컨트롤러의 상태 이름과 정확히 같아야 한다.
// 원본 컨트롤러는 BlueSlime.controller이고, 나머지 보스는 그 상태를 그대로 쓰면서 클립만 자기 그림으로 바꾼 Animator Override Controller를 쓴다. (GreenSlime.overrideController, OrangeSlime.overrideController)
// 지금은 공통 상태 Idle(Slime-Idle 0 ~ 6 반복)만 있고, 그 해시는 EnemyAnimation에 있다.
// 고유 상태(이동·점프·공격 등)를 만들면 여기에 해시를 추가한다.
public class SlimeAnimation : EnemyAnimation
{
}
