using System.Collections.Generic;
using UnityEngine;

// 카드 도감
public class UI_Collection : MonoBehaviour
{
    // 전체 카드 리스트 가져오기
    // 전체 카드 생성 : 뒤집힌 채로
    // 그 중 가지고 있는 카드는 오픈

    [SerializeField]
    Transform root;
    [SerializeField]
    UI_CollectCardView cardPrefab;
    [SerializeField]
    UI_CardView cardView;

    List<CardData> AllCards = new List<CardData>();
    List<UI_CollectCardView> cards = new List<UI_CollectCardView>();

    bool isFirstInit = true;

    void OnEnable()
    {
        AllCards = GameManager.Instance.DeckManager.GetAllCards();

        if (isFirstInit)
        {
            for (int i = 0; i < AllCards.Count; i++)
            {
                UI_CollectCardView card = Instantiate(cardPrefab, root);
                cards.Add(card);
            }

            isFirstInit = false;
        }

        for (int i = 0; i < AllCards.Count; i++)
        {
            cards[i].SetCard(AllCards[i], cardView, GameManager.Instance.SaveManager.IsUnlocked(AllCards[i].description));
        }
    }
}
