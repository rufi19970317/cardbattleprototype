using UnityEngine;

// 인게임 용 카드 덱 클래스
public class Deck
{
    CardInstance[] cards = new CardInstance[6];

    public Deck(CardData[] cardDatas)
    {
        for(int i = 0; i < 6; i++)
        {
            cards[i] = new CardInstance(cardDatas[i]);
        }
    }

    public Deck(CardInstance[] cards)
    {
        for(int i = 0; i < 6; i++)
        {
            this.cards[i] = cards[i];
        }
    }

    public CardInstance[] GetCards()
    {
        return cards;
    }

    public void Clear()
    {
        for(int i = 0; i < cards.Length; i++)
            cards[i].Clear();
    }
}
