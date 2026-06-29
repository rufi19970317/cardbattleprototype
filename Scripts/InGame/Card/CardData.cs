using UnityEngine;

// 카드 종류
public enum CardType
{
    Normal,
    Archer,
    Warrior,
    Healer,
    Magician,
    Joker
}

[CreateAssetMenu(fileName = "CardData", menuName = "ScriptableObject/Card Data")]
public class CardData : ScriptableObject
{
    public CardType cardType;   // 카드 종류
    public int maxHP;           // 카드 최대 HP
    public GameObject model;    // 카드 3D 모델
    public Sprite image;        // 카드 일러스트
    public string description;  // 현재 string id로 사용 중
}
