using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 필드용 카드 UI
public class UI_BoardCardView : UI_LongPressCardView
{
    private CardZone zone;

    public void Init(CardZone zone)
    {
        this.zone = zone;
    }

    protected override void OnLongPress()
    {
        BoardManager.Instance.SetActiveCardView(zone);
    }

    protected override void OnClick()
    {
        BoardManager.Instance.ClickCard(zone);
    }
}
