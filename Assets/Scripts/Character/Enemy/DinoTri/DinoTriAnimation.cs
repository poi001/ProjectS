// DinoTri 전용 애니메이션. DinoTri 컨트롤러의 고유 상태 이름(해시)을 담당한다. 컨트롤러의 상태 이름과 정확히 같아야 한다.
// 지금은 공통 상태 Idle(dino_tri_idle 0 ~ 5 반복)과 Dead만 있고, 그 해시는 EnemyAnimation에 있다.
// Dead는 사망 시트가 없어 주저앉는 그림(dino_tri_sit_1_start 0 ~ 7)을 한 번 재생하고 마지막 그림에서 멈추는 임시 클립(DinoTri_Dead)을 쓴다.
// 고유 상태(이동·앉기·공격 등)를 만들면 여기에 해시를 추가한다.
public class DinoTriAnimation : EnemyAnimation
{
}
