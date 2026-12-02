// DinoRex 전용 애니메이션. DinoRex 컨트롤러의 고유 상태 이름(해시)을 담당한다. 컨트롤러의 상태 이름과 정확히 같아야 한다.
// 지금은 공통 상태 Idle(dino_rex_idle 0 ~ 4 반복)과 Dead만 있고, 그 해시는 EnemyAnimation에 있다.
// Dead는 사망 시트가 없어 피격 그림(dino_rex_hurt)을 거꾸로(3 → 0) 한 번 재생하고 마지막 그림에서 멈추는 임시 클립(DinoRex_Dead)을 쓴다.
// 고유 상태(이동·공격 등)를 만들면 여기에 해시를 추가한다.
public class DinoRexAnimation : EnemyAnimation
{
}
