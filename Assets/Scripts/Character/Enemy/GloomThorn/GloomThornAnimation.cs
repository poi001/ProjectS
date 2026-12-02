using UnityEngine;

// GloomThorn 전용 애니메이션. GloomThorn 컨트롤러의 고유 상태 이름(해시)을 담당한다. 컨트롤러의 상태 이름과 정확히 같아야 한다.
// 공통 상태(Idle, Dead)의 해시는 EnemyAnimation에 있다.
// Dead는 Bush_Monster-Die 0 ~ 14를 한 번 재생하고 마지막 그림에서 멈추는 클립(GloomThorn_Dead)을 쓴다.
public class GloomThornAnimation : EnemyAnimation
{
    // 이동. Bush_Monster-Run 0 ~ 6을 반복 재생한다.
    public static readonly int Move = Animator.StringToHash("Move");
    // 공격. Bush_Monster-Attack 0 ~ 17을 한 번 재생한다. 가시를 펼친 그림은 4 ~ 12번이다.
    public static readonly int Attack = Animator.StringToHash("Attack");
    // 스킬. 공격과 같은 그림(Bush_Monster-Attack 0 ~ 17)을 한 번 재생한다. 클립은 따로(GloomThorn_Skill) 둔다.
    public static readonly int Skill = Animator.StringToHash("Skill");
    // 스턴. Bush_Monster-Hit 0 ~ 3을 반복 재생한다.
    public static readonly int Stun = Animator.StringToHash("Stun");
}
