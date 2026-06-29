using UnityEngine;

// 스테이지 별 적 덱 저장용
[CreateAssetMenu(fileName = "EnemyDeckData", menuName = "ScriptableObject/EnemyDeckData")]
public class EnemyDeckData : ScriptableObject
{
    public CardData[] cards = new CardData[6];
}
