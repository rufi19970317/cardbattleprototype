using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 카드 UI (공용)
public class UI_CardView : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] Image cardImage;
    [SerializeField] TMP_Text hpText;
    [SerializeField] TMP_Text cardNameText;
    [SerializeField] TMP_Text cardTypeText;
    [SerializeField] GameObject backCard;

    public virtual void OnPointerDown(PointerEventData eventData) { }
    public virtual void OnPointerExit(PointerEventData eventData) { }
    public virtual void OnPointerUp(PointerEventData eventData) { }

    // 카드 설정
    public void SetCard(CardInstance card)
    {
        SetUI(card.Data);
        Refresh(card.CurrentHP, card.Data.image);
    }

    public void SetCard(CardData card)
    {
        SetUI(card);
        Refresh(card.maxHP, card.image);
    }

    public void SetCard(CardData card, bool isCollect)
    {
        SetFrontVisible(isCollect);
        if (!isCollect) return;

        SetUI(card);
        Refresh(card.maxHP, card.image);
    }

    // UI 세팅
    protected void SetUI(CardData data)
    {
        cardNameText.text = data.description;
        cardTypeText.text = data.cardType.ToString();
    }

    // UI 업데이트
    public void Refresh(int nowHP, Sprite image = null)
    {
        if(image != null) cardImage.sprite = image;
        hpText.text = nowHP.ToString();
    }

    // 카드 앞, 뒷면 정하기
    private void SetFrontVisible(bool isVisible)
    {
        hpText.transform.parent.gameObject.SetActive(isVisible);
        cardNameText.transform.parent.gameObject.SetActive(isVisible);
        cardTypeText.transform.parent.gameObject.SetActive(isVisible);
        backCard.SetActive(!isVisible);
    }
}
