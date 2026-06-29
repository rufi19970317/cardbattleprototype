using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// 카드 놓는 곳
public class CardZone : MonoBehaviour
{
    public Team owner { get; private set; }
    public int num { get; private set; }
    public CardInstance card { get; private set; }
    
    // 월드 내 카드 UI
    [SerializeField] UI_BoardCardView cardView;
    [SerializeField] Image selectUI;
    [SerializeField] Transform modelPos;
    [SerializeField] UI_HP hpUI;

    GameObject cardmodel;
    
    // 초기화
    public void Init(Team owner, int num)
    {
        this.owner = owner;
        this.num = num;

        hpUI.SetHP(transform);
        hpUI.gameObject.SetActive(false);
        cardView.Init(this);
    }

    // 카드 세팅
    public void SetCard(CardInstance card)
    {
        this.card = card;
        card.SetCardZone(this);

        // 카드 모델 가져오기
        cardmodel = card.model;
        cardmodel.SetActive(true);

        cardmodel.transform.parent = modelPos;
        cardmodel.transform.position = modelPos.position;
        cardmodel.transform.rotation = modelPos.rotation;

        cardmodel.GetComponent<ModelAnimator>().SaveRotate();
        cardmodel.GetComponent<ModelAnimator>().SetFX(FX.Spawn);

        // 카드 오브젝트 UI 갱신
        cardView.SetCard(card);
        cardView.gameObject.SetActive(true);

        hpUI.UpdateHP(card.CurrentHP, card.Data.maxHP);
        hpUI.gameObject.SetActive(true);
    }

    // 사망 확인
    public bool DeadCheck()
    {
        if (card != null && card.IsDead)
        {
            card.SetAnimation(ModelAnimState.Dead);
            return true;
        }
        return false;
    }

    // 사망 처리
    public void DestroyCard()
    {
        if (card != null && card.IsDead)
        {
            card = null;
            cardView.gameObject.SetActive(false);
            hpUI.gameObject.SetActive(false);
            cardmodel.SetActive(false);
        }
    }

    // 카드 오브젝트 UI 갱신
    public void Refresh()
    {
        if (card == null) return;

        hpUI.UpdateHP(card.CurrentHP, card.Data.maxHP);
        if (cardView.gameObject.activeSelf)
        {
            cardView.Refresh(card.CurrentHP);
        }
    }

    // 받은 데미지 UI Text 표시
    public void ShowDamageText(int damage)
    {
        hpUI.Show(damage);
    }

    // 카드 선택 마크 표시
    public void SetActiveSelectUI(bool isActive, Team owner = Team.Player)
    {
        selectUI.gameObject.SetActive(isActive);
        if (owner == Team.Player) selectUI.color = Color.green;
        else selectUI.color = Color.red;
    }

    public UI_BoardCardView GetBoardCardView()
    {
        return cardView;
    }
}