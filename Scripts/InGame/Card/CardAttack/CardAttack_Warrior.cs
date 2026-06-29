using System.Collections.Generic;
using UnityEngine;

public class CardAttack_Warrior : CardAttack
{
    // 타겟 및 좌우 랜덤 1명 추가 공격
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

        int mainDamage = user.CurrentHP;
        int additionalDamage = Mathf.Max(1, user.CurrentHP / 2);
        int counterDamage = target.CurrentHP;

        target.TakeDamage(mainDamage);
        user.TakeDamage(counterDamage, true);

        List<int> adjacentSlots = GetAdjacentTargetSlots(enemyBoard, targetSlotIndex);

        if (adjacentSlots.Count == 0)
        {
            return;
        }

        int randomIndex = Random.Range(0, adjacentSlots.Count);
        int selectedSlotIndex = adjacentSlots[randomIndex];

        CardInstance additionalTarget = enemyBoard.GetCardZones()[selectedSlotIndex].card;

        additionalTarget.TakeDamage(additionalDamage);
    }

    // 랜덤 확인
    private List<int> GetAdjacentTargetSlots(Board board, int centerSlotIndex)
    {
        List<int> result = new List<int>();

        int leftIndex = centerSlotIndex - 1;
        int rightIndex = centerSlotIndex + 1;

        CardZone[] zones = board.GetCardZones();

        if (leftIndex >= 0 && zones[leftIndex].card != null && !zones[leftIndex].card.IsDead)
        {
            result.Add(leftIndex);
        }

        if (rightIndex < zones.Length && zones[rightIndex].card != null && !zones[rightIndex].card.IsDead)
        {
            result.Add(rightIndex);
        }

        return result;
    }
}
