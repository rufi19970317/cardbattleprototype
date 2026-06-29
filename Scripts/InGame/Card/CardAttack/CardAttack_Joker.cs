using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class CardAttack_Joker : CardAttack
{
    // 자폭 공격 (지정)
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

        int attackDamage = target.CurrentHP;
        int counterDamage = user.CurrentHP;

        target.TakeDamage(attackDamage);
        user.TakeDamage(counterDamage, true);
    }

    // 자폭 스킬 (랜덤)
    public override Transform OnTurnStart(CardInstance owner, Board myBoard, Board enemyBoard)
    {
        List<int> adjacentSlots = GetAdjacentTargetSlots(enemyBoard);
        Transform target = null;

        if (adjacentSlots.Count == 0)
        {
            return target;
        }

        int randomIndex = Random.Range(0, adjacentSlots.Count);
        int selectedSlotIndex = adjacentSlots[randomIndex];

        CardInstance additionalTarget = enemyBoard.GetCardZones()[selectedSlotIndex].card;

        int attackDamage = additionalTarget.CurrentHP;
        int counterDamage = owner.CurrentHP;

        additionalTarget.TakeDamage(attackDamage);
        owner.TakeDamage(owner.CurrentHP, true);
        target = additionalTarget.model.transform;

        return target;
    }

    // 랜덤 확인
    private List<int> GetAdjacentTargetSlots(Board board)
    {
        List<int> result = new List<int>();

        CardZone[] zones = board.GetCardZones();

        for(int i = 0; i < zones.Length; i++)
        {
            result.Add(i);
        }

        return result;
    }
}
