using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UI_DeckEditor : MonoBehaviour
{
    // 메인용 : 강화 카드 적용 안함
    [SerializeField] UI_DeckCardView[] deckCardUIs = new UI_DeckCardView[6];
    [SerializeField] UI_DeckCardView[] havingCardUIs = new UI_DeckCardView[3];
    [SerializeField] UI_CardView cardViewUI;

    // 가진 카드 가져오기
    CardData[] nowDeck = new CardData[6];
    List<CardData> havingCardsWithoutDeck = new List<CardData>();

    // 페이지 버튼
    [SerializeField] Transform pageBtnRoot;
    [SerializeField] Button pageBtn;

    // 삽입 / 삭제 버튼
    [SerializeField] UI_DeckButton deckBtn;

    // 세이브 버튼
    [SerializeField] Button saveBtn;

    bool isFirst = false;
    UI_DeckCardView currentCard;

    void OnEnable()
    {
        Init();
    }

    // 덱 및 소지한 카드 가져오기
    void Init()
    {
        nowDeck = GameManager.Instance.DeckManager.GetPlayerDeck();
        Dictionary<CardData, int> havingCards = GameManager.Instance.DeckManager.GetHavingCards();
        havingCardsWithoutDeck.Clear();
        saveBtn.interactable = false;
        
        foreach (KeyValuePair<CardData, int> data in havingCards)
        {
            for (int i = 0; i < data.Value; i++)
            {
                havingCardsWithoutDeck.Add(data.Key);
            }
            Debug.Log(data.Key.description + " : " + data.Value);
        }

        for (int i = 0; i < nowDeck.Length; i++)
        {
            havingCardsWithoutDeck.Remove(nowDeck[i]);
        }

        for (int i = 0; i < deckCardUIs.Length; i++)
        {
            deckCardUIs[i].SetEditor(this, true, i);
            if (nowDeck[i] == null)
                deckCardUIs[i].SetCard(null, cardViewUI, false);
            else
                deckCardUIs[i].SetCard(nowDeck[i], cardViewUI, true);
        }

        for (int i = 0; i < havingCardUIs.Length; i++)
        {
            havingCardUIs[i].SetEditor(this, false, i);
        }

        FirstInit();

        ChangePage(0);

        deckBtn.gameObject.SetActive(false);
    }

    // 첫 시작 시에만 실행할 함수
    void FirstInit()
    {
        if(!isFirst)
        {
            // 버튼  생성
            for (int i = 0; i < 12; i++)
            {
                int index = i;
                Button nowBtn = Instantiate(pageBtn, pageBtnRoot);
                nowBtn.onClick.AddListener(() => ChangePage(index));
                TMP_Text nowText = nowBtn.GetComponentInChildren<TMP_Text>();
                nowText.text = (i + 1).ToString();
            }
            isFirst = true;

            deckBtn.Init(this);
        }
    }

    // 소지 카드 페이지 갱신 및 교체
    void ChangePage(int pageNum)
    {
        if (havingCardsWithoutDeck.Count > 0)
        {
            for (int i = 0; i <= (havingCardsWithoutDeck.Count - 1) / 3; i++)
            {
                pageBtnRoot.GetChild(i).gameObject.SetActive(true);
            }
            for (int i = ((havingCardsWithoutDeck.Count - 1) / 3) + 1; i < 12; i++)
            {
                pageBtnRoot.GetChild(i).gameObject.SetActive(false);
            }
        }

        for (int i = 0; i < havingCardUIs.Length; i++)
        {
            // having card : 0p => 0, 1, 2
            int nowNum = (pageNum * 3) + i;
            Debug.Log("Now Page Card Num : " + nowNum);
            if (havingCardsWithoutDeck.Count <= nowNum)
                havingCardUIs[i].SetCard(null, cardViewUI, false);
            else
                havingCardUIs[i].SetCard(havingCardsWithoutDeck[nowNum], cardViewUI, true);
        }

        if (currentCard != null)
            OnCancel();
    }

    // 버튼 켜기
    public void OnEditButton(UI_DeckCardView currentCard)
    {
        if(this.currentCard != null)
        {
            OnCancel();
        }

        this.currentCard = currentCard;
        currentCard.OnSelect(true);
        deckBtn.SetUI(currentCard.isDeck);
        deckBtn.transform.position = currentCard.transform.position;
        deckBtn.gameObject.SetActive(true);
    }

    // 버튼 실행
    public void OnConfirm()
    {
        if(currentCard.isDeck)
        {
            // 덱 내 선택한 카드 제거
            RemoveCard();
        }
        else
        {
            // 선택한 소지 카드를 덱에 넣기
            InsertCard();
        }
    }

    // 카드 추가
    void InsertCard()
    {
        CardData tempCard = currentCard.GetCard();
        OnCancel();

        // 덱에 빈자리가 있을 경우, 채워넣기
        for (int i = 0; i < nowDeck.Length; i++)
        {
            if (nowDeck[i] == null)
            {
                nowDeck[i] = tempCard;
                havingCardsWithoutDeck.Remove(tempCard);
                
                deckCardUIs[i].SetCard(nowDeck[i], cardViewUI, true);

                ChangePage(0);

                saveBtn.interactable = true;
                for (int j = 0; j < nowDeck.Length; j++)
                {
                    if (nowDeck[j] == null)
                    {
                        saveBtn.interactable = false;
                        break;
                    }
                }
                break;
            }
        }
    }

    // 카드 제거
    void RemoveCard()
    {
        CardData tempCard = currentCard.GetCard();
        int cardNum = currentCard.cardNum;
        nowDeck[cardNum] = null;
        currentCard.SetCard(null, cardViewUI, false);
        OnCancel();

        havingCardsWithoutDeck.Add(tempCard);

        ChangePage(0);
        saveBtn.interactable = false;
    }

    // 취소 버튼
    public void OnCancel()
    {
        currentCard.OnSelect(false);
        currentCard = null;
        deckBtn.gameObject.SetActive(false);
    }

    // 덱 저장하기
    public void Save()
    {
        GameManager.Instance.DeckManager.SaveDeck(nowDeck);
    }
}
