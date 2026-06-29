using UnityEngine;

// 카드 종류 별 공격
public abstract class CardAttack
{
    // 기본 공격
    public abstract void Use(CardInstance user, CardInstance target, Board myBoard, Board enemyBoard, int targetSlotIndex);

    // 턴 시작 시, 스킬 사용
    public virtual Transform OnTurnStart(CardInstance owner, Board myBoard, Board enemyBoard)
    {
        return null;
    }
}