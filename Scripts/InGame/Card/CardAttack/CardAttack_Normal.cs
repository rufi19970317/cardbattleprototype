using UnityEngine;

public class CardAttack_Normal : CardAttack
{
    // 기본 공격 : 반격 데미지 입음
    public override void Use(CardInstance user, CardInstance target, Board myBoard, Board enemyBoard, int targetSlotIndex)
    {
        if (user == null || target == null)
        {
            return;
        }

        if (user.IsDead || target.IsDead)
        {
            return;
        }

        int attackDamage = user.CurrentHP;
        int counterDamage = target.CurrentHP;

        target.TakeDamage(attackDamage);
        user.TakeDamage(counterDamage, true);
    }
}
