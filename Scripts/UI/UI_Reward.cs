using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_Reward : MonoBehaviour
{
    [SerializeField]
    List<UI_CardView> rewardCard = new List<UI_CardView>();
    [SerializeField]
    List<TMP_Text> rewardCount = new List<TMP_Text>();

    public void SetReward(List<CardData> cardDatas, List<int> rewardCount)
    {
        for(int i = 0; i < rewardCard.Count; i++)
        {
            rewardCard[i].SetCard(cardDatas[i]);
            this.rewardCount[i].text = rewardCount[i].ToString();
        }
    }
}
