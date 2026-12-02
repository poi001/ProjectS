using UnityEngine;

// Pengu 전용 애니메이션. Pengu 컨트롤러의 고유 상태 이름(해시)을 담당한다. 컨트롤러의 상태 이름과 정확히 같아야 한다.
// 공통 상태(Idle, Dead)의 해시는 EnemyAnimation에 있다.
// Dead는 pengu_death 0 ~ 6을 한 번 재생하고 마지막 그림(쓰러진 모습)에서 멈추는 클립(Pengu_Dead)을 쓴다.
public class PenguAnimation : EnemyAnimation
{
    // 이동. pengu_move 0 ~ 7을 반복 재생한다.
    public static readonly int Move = Animator.StringToHash("Move");
    // 공격(쪼기). pengu_attack_peck 0 ~ 10을 한 번 재생한다. 부리가 앞으로 나오는 그림은 3 ~ 5번이다.
    public static readonly int Attack = Animator.StringToHash("Attack");
    // 스킬(광선). pengu_attack_ray 0 ~ 13을 한 번 재생한다. 부리에서 광선이 나가는 그림은 7번부터다.
    public static readonly int Skill = Animator.StringToHash("Skill");
    // 소환. pengu_attack_ice 0 ~ 7을 한 번 재생한다.
    public static readonly int Spawn = Animator.StringToHash("Spawn");
    // 슬라이딩. pengu_slide 0 ~ 4를 반복 재생한다.
    public static readonly int Sliding = Animator.StringToHash("Sliding");
    // 피격. pengu_hurt 0 ~ 3을 반복 재생한다.
    public static readonly int Hurt = Animator.StringToHash("Hurt");
}
