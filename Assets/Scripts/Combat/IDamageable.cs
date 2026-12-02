// 데미지를 받을 수 있는 대상(플레이어, 보스) 공통 인터페이스.
public interface IDamageable
{
    // 피격이 실제로 적용되었으면 true를 반환한다. (이미 사망한 경우 등은 false)
    // 실드가 피해를 모두 받아 내도 맞은 것이므로 true다. 실제로 적용된 양은 DamageTakenEvent(Amount, ShieldAbsorbed)로 알린다.
    bool TakeDamage(DamageInfo damageInfo);
}
