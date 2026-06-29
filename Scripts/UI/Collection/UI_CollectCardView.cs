using UnityEngine;
using UnityEngine.EventSystems;

// 카드 도감 용 카드 UI
public class UI_CollectCardView : UI_PreviewCardView
{
    public void SetCard(CardData card, UI_CardView cardView, bool isCollect = true)
    {
        SetPreviewCard(card, cardView, isCollect);
    }
}
