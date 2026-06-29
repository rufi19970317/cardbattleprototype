using System.Collections.Generic;
using UnityEngine;

// 보드 내 카드 관리
public class Board : MonoBehaviour
{
    [SerializeField] CardZone[] battleZones = new CardZone[3];
    Queue<CardInstance> waitCards = new Queue<CardInstance>();

    // 카드 초기화
    public void Init(Team owner)
    {
        waitCards.Clear();

        for (int i = 0; i < 3; i++)
        {
            battleZones[i].Init(owner, i);
        }
    }

    // 카드 세팅 : 전장에 3장 배치, 나머지 카드를 대기열에 저장
    public void AddCards(Deck deck)
    {
        CardInstance[] cards = deck.GetCards();
        for(int i = 0; i < cards.Length; i++)
        {
            // 카드 자동 배치
            if (i <= 2)
            {
                battleZones[i].SetCard(cards[i]);
            }
            // 나머지는 대기 상태로
            else
                waitCards.Enqueue(cards[i]);
        }

        RefreshZone();
    }

    // 사망 판정
    public bool DeadCheck()
    {
        bool isDead = false;
        for(int i = 0; i < 3; i ++)
        {
            if (battleZones[i].DeadCheck())
                isDead = true;
        }
        return isDead;
    }

    // 사망 처리
    public void DestroyCards()
    {
        for (int i = 0; i < 3; i++)
        {
            battleZones[i].DestroyCard();
        }
    }

    // 필드 새로고침
    public bool RefreshZone()
    {
        bool isSpawn = false;
        for(int i = 0; i < 3; i++)
        {
            battleZones[i].Refresh();

            // 비어있을 경우, 큐에서 가져오기
            if(battleZones[i].card == null && waitCards.Count > 0)
            {
                battleZones[i].SetCard(waitCards.Dequeue());
                isSpawn = true;
            }
        }

        return isSpawn;
    }

    // 카드 선택 마크 표시
    public void SetActiveSelectMarkAll(bool isActive)
    {
        for(int i = 0; i < 3; i++)
        {
            if (battleZones[i].card != null)
                battleZones[i].SetActiveSelectUI(isActive);
        }
    }

    public CardZone[] GetCardZones()
    {
        return battleZones;
    }

    public bool IsDeadAll()
    {
        for(int i = 0; i < battleZones.Length; i++)
        {
            if (battleZones[i].card != null)
                return false;
        }
        return true;
    }

    public int GetNumWaitCards()
    {
        return waitCards.Count;
    }
}