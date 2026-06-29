using UnityEngine;

public class CardAttack_Magician : CardAttack
{
    // 원거리 공격 : 아처와 동일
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

    // 광역 스킬 : 전체 1 데미지
    public override Transform OnTurnStart(CardInstance owner, Board myBoard, Board enemyBoard)
    {
        CardZone[] zones = enemyBoard.GetCardZones();
        Transform target = null;

        for (int i = 0; i < zones.Length; i++)
        {
            CardInstance ally = zones[i].card;

            if (ally == null)
                continue;

            if (ally == owner)
                continue;

            if (ally.IsDead)
                continue;

            ally.TakeDamage(1);
            target = ally.model.transform;
        }
        return target;
    }
}
