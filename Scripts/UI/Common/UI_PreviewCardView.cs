using UnityEngine;

// 길게 눌러 공용 카드 상세 뷰를 여는 카드 UI 공통 기반
public abstract class UI_PreviewCardView : UI_LongPressCardView
{
    private UI_CardView cardViewUI;
    private CardData currentCard;
    private bool isFrontVisible;

    protected CardData CurrentCard => currentCard;
    protected bool IsFrontVisible => isFrontVisible;

    protected void SetPreviewCard(CardData card, UI_CardView cardView, bool showFront)
    {
        currentCard = card;
        cardViewUI = cardView;
        isFrontVisible = showFront;
        base.SetCard(card, showFront);
    }

    // 상세 카드 UI 열기
    public void SetActiveCardView()
    {
        cardViewUI.SetCard(currentCard, isFrontVisible);
        cardViewUI.gameObject.SetActive(true);
    }

    protected sealed override void OnLongPress()
    {
        SetActiveCardView();
    }
}
