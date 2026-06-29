using UnityEngine;

public class CardAttack_Healer : CardAttack
{
    // 기본 타입과 동일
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

    // 턴 시작 시, 자신을 제외한 아군 회복
    public override Transform OnTurnStart(CardInstance owner, Board myBoard, Board enemyBoard)
    {
        CardZone[] zones = myBoard.GetCardZones();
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

            if (ally.CurrentHP == ally.Data.maxHP)
                continue;

            ally.Heal(1);
            target = ally.model.transform;
        }
        return target;
    }
}
