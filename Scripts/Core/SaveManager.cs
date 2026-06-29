using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 세이브 데이터 문자열
[Serializable]
public class PlayerCardSaveData
{
    public List<string> unlockedCards = new List<string>();
    public List<string> havingCards = new List<string>();
    public List<string> deckCards = new List<string>();
}

public class SaveManager
{
    // JSON을 통한 세이브 데이터 관리

    private PlayerCardSaveData saveData;

    string SavePath => Path.Combine(Application.persistentDataPath, "card_save.json");

    public SaveManager()
    {
        Load();
    }

    // 전체 데이터 불러오기
    void Load()
    {
        if (!File.Exists(SavePath))
        {
            saveData = new PlayerCardSaveData();
            Save();
            return;
        }

        try
        {
            string json = File.ReadAllText(SavePath);
            saveData = JsonUtility.FromJson<PlayerCardSaveData>(json);

            if (saveData == null)
                saveData = new PlayerCardSaveData();

            if (saveData.unlockedCards == null)
                saveData.unlockedCards = new List<string>();

            if (saveData.havingCards == null)
                saveData.havingCards = new List<string>();

            if (saveData.deckCards == null)
                saveData.deckCards = new List<string>();
        }
        catch (System.Exception exception)
        {
            Debug.LogError($"카드 저장 데이터 불러오기 실패: {exception.Message}");
            saveData = new PlayerCardSaveData();
        }
    }

    // 전체 데이터 저장
    void Save()
    {
        try
        {
            string json = JsonUtility.ToJson(saveData, true);
            File.WriteAllText(SavePath, json);
        }
        catch (System.Exception exception)
        {
            Debug.LogError($"카드 저장 데이터 저장 실패: {exception.Message}");
        }
    }

    // 플레이어 덱 목록 저장
    public void SaveDeck(CardData[] deckCards)
    {
        saveData.deckCards.Clear();

        for (int i = 0; i < deckCards.Length; i++)
        {
            CardData card = deckCards[i];

            if (card != null)
                saveData.deckCards.Add(card.description);
        }

        Save();
    }

    // 플레이어가 소지한 전체 카드 저장
    public void SaveCards(Dictionary<CardData, int> havingCards)
    {
        saveData.havingCards.Clear();

        foreach(KeyValuePair<CardData, int> data in havingCards)
        {
            for(int i = 0; i < data.Value; i++)
            {
                CardData card = data.Key;

                if (card != null)
                {
                    saveData.havingCards.Add(card.description);

                    // 카드 첫 획득 시, 카드 도감 해금
                    if (!IsUnlocked(card.description))
                    {
                        if (string.IsNullOrWhiteSpace(card.description))
                            Debug.LogWarning("해금할 카드 ID가 비어 있습니다.");

                        if (!saveData.unlockedCards.Contains(card.description))
                            saveData.unlockedCards.Add(card.description);
                    }
                }
            }
        }

        Save();
    }

    // 저장된 플레이어 덱 가져오기
    public List<CardData> LoadDeck(List<CardData> database)
    {
        List<CardData> deckCards = new List<CardData>();

        for (int i = 0; i < saveData.deckCards.Count; i++)
        {
            string cardId = saveData.deckCards[i];

            // 전체 카드 목록에서 string 비교
            CardData card = database.Find(x => x.description == cardId);

            if (card != null)
                deckCards.Add(card);
            else
                Debug.LogWarning($"데이터베이스에 존재하지 않는 카드 ID: {cardId}");
        }

        return deckCards;
    }

    // 플레이어가 소지한 전체 카드 가져오기
    public Dictionary<CardData, int> LoadCards(List<CardData> database)
    {
        Dictionary<CardData, int> havingCards = new Dictionary<CardData, int>();

        for (int i = 0; i < saveData.havingCards.Count; i++)
        {
            string cardId = saveData.havingCards[i];

            // 전체 카드 목록에서 string 비교
            CardData card = database.Find(x => x.description == cardId);

            if (card != null)
            {
                if(!havingCards.ContainsKey(card))
                    havingCards.Add(card, 1);
                else
                    havingCards[card]++;
            }
            else
                Debug.LogWarning($"데이터베이스에 존재하지 않는 카드 ID: {cardId}");
        }

        return havingCards;
    }

    // 카드가 현재 해금 상태인지
    public bool IsUnlocked(string cardId)
    {
        return saveData.unlockedCards.Contains(cardId);
    }

    // 세이브 데이터 초기화
    public void ResetSaveData()
    {
        saveData = new PlayerCardSaveData();
        Save();
    }
}
