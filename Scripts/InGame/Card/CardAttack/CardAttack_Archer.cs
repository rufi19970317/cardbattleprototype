using UnityEngine;

public class CardAttack_Archer : CardAttack
{
    // 원거리 공격 : 반격 데미지 없음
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

        int damage = user.CurrentHP;
        target.TakeDamage(damage);
    }
}
