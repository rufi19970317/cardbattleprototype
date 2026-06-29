using UnityEngine;
using System.Collections.Generic;

// 플레이어 덱 및 적 덱 관리
public class DeckManager : MonoBehaviour
{
    [SerializeField] List<CardData> AllCards = new List<CardData>(); // 전체 카드 목록
    [SerializeField] CardData[] DefaultPlayerDeck = new CardData[6]; // 기본 덱 구성
    [SerializeField] EnemyDeckData[] enemyDecks = new EnemyDeckData[10]; // 스테이지 별 적 덱 목록 : 총 10 스테이지

    // 메인화면 용
    CardData[] playerDeck = new CardData[6];
    Dictionary<CardData, int> havingCards = new Dictionary<CardData, int>();

    SaveManager saveManager;

    // 첫 실행 시, 초기화
    public void Init(SaveManager saveManager)
    {
        this.saveManager = saveManager;

        // 플레이어 덱
        List<CardData> tempdeck = saveManager.LoadDeck(AllCards);

        if (tempdeck.Count != 6)
        {
            // 덱 목록이 비정상일 경우, Default 덱 적용 및 저장
            saveManager.SaveDeck(DefaultPlayerDeck);
            playerDeck = DefaultPlayerDeck;
        }
        else
            playerDeck = tempdeck.ToArray();

        // 플레이어 전체 소지 카드
        Dictionary<CardData, int> tempCards = saveManager.LoadCards(AllCards);
        int count = 0;

        foreach(KeyValuePair<CardData, int> data in tempCards)
        {
            count += tempCards[data.Key];
        }

        if (tempCards.Count < 6)
        {
            // 전체 카드 수가 비정상일 경우, Default 덱 적용 및 저장
            Dictionary<CardData, int> temps = new Dictionary<CardData, int>();

            for(int i = 0; i < DefaultPlayerDeck.Length; i++)
            {
                if (!temps.ContainsKey(DefaultPlayerDeck[i]))
                    temps.Add(DefaultPlayerDeck[i], 2);
                else
                    temps[DefaultPlayerDeck[i]] += 2;

            }

            saveManager.SaveCards(temps);
            havingCards = temps;
        }
        else
            havingCards = tempCards;
    }

    // 플레이어 카드 획득
    public void AddNewCard(CardData newCard, int count)
    {
        if (havingCards.ContainsKey(newCard))
            havingCards[newCard] += count;
        else
            havingCards.Add(newCard, count);

        saveManager.SaveCards(havingCards);
    }

    // 플레이어 덱 저장
    public void SaveDeck(CardData[] changeDeck)
    {
        playerDeck = (CardData[])changeDeck.Clone();
        saveManager.SaveDeck(playerDeck);
    }

    public List<CardData> GetAllCards()
    {
        return AllCards;
    }

    public CardData[] GetPlayerDeck()
    {
        return (CardData[])playerDeck.Clone();
    }

    public Dictionary<CardData, int> GetHavingCards()
    {
        return new Dictionary<CardData, int>(havingCards);
    }

    #region 인게임
    // 신규 게임 세팅

    // 게임 시작 시, 사용할 플레이어 덱 : 게임 진행 중, 강화 수치 적용
    List<CardInstance> nowHavingCardsWithoutDeck = new List<CardInstance>();
    Deck nowPlayerDeck; // 현재 스테이지의 플레이어 덱
    Deck nowEnemyDeck; // 현재 스테이지의 적 덱

    public void SetPlayerDeck_NewGame()
    {
        // 플레이어 덱 생성

        // 전체 소지 카드에서 덱 카드를 빼고 계산
        // 인게임 내에서 덱 전환 및 카드 강화가 가능하도록 (현재 미구현)

        nowHavingCardsWithoutDeck.Clear();

        foreach (KeyValuePair<CardData, int> data in havingCards)
        {
            for (int i = 0; i < data.Value; i++)
                nowHavingCardsWithoutDeck.Add(new CardInstance(data.Key));
        }

        CardInstance[] tempDeck = new CardInstance[6];
        for(int i = 0; i < playerDeck.Length; i++)
        {
            CardInstance tempCard = nowHavingCardsWithoutDeck.Find(x => x.Data == playerDeck[i]);
            if (tempCard == null)
            {
                Debug.Log("덱 오류");
                return;
            }
            else
            {
                nowHavingCardsWithoutDeck.Remove(tempCard);
                tempDeck[i] = tempCard;
            }
        }

        nowPlayerDeck = new Deck(playerDeck);
    }

    // 다음 스테이지를 위한 덱 초기화
    public void SetDeck_NextStage(int nowStage)
    {
        if (nowStage >= 10) return;

        if (nowPlayerDeck != null)
            nowPlayerDeck.Clear();
        if (nowEnemyDeck != null)
            nowEnemyDeck.Clear();

        nowEnemyDeck = new Deck(enemyDecks[nowStage].cards);
    }

    public Deck GetNowPlayerDeck()
    {
        nowPlayerDeck.Clear();
        return nowPlayerDeck;
    }

    public Deck GetNowEnemyDeck()
    {
        nowEnemyDeck.Clear();
        return nowEnemyDeck;
    }
    #endregion
}
