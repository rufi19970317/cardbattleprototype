using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_CardButton : UI_ActionCancelButton
{
    void Start()
    {
        Bind(BoardManager.Instance.OnConfirm, BoardManager.Instance.OnCancel);
    }

    public void SetUI(Team owner, CardZone zone)
    {
        SetActionText(owner == Team.Player ? "Attack" : "Confirm");

        // UI 위치 조정
        transform.position = Camera.main.WorldToScreenPoint(zone.transform.position);
    }
}
