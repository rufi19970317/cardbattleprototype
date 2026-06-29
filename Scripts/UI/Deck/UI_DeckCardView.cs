using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 덱 에디터 용 카드 UI
public class UI_DeckCardView : UI_PreviewCardView
{
    [SerializeField] private Image SelectImage;

    private UI_DeckEditor deckEditor;

    public int cardNum { get; private set; }
    public bool isDeck { get; private set; } = true;

    public void SetEditor(UI_DeckEditor deckEditor, bool isDeck, int cardNum)
    {
        this.deckEditor = deckEditor;
        this.isDeck = isDeck;
        this.cardNum = cardNum;
    }

    public void SetCard(CardData card, UI_CardView cardView, bool isNotNull)
    {
        SetPreviewCard(card, cardView, isNotNull);
    }

    public CardData GetCard()
    {
        return CurrentCard;
    }

    // 카드 선택
    public void OnSelect(bool isSelect)
    {
        SelectImage.color = isSelect ? Color.green : Color.white;
    }

    // 에디터 버튼 켜기
    protected override void OnClick()
    {
        if (IsFrontVisible) deckEditor.OnEditButton(this);
    }
}
