using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_DeckButton : UI_ActionCancelButton
{
    // 덱 에디터 함수 가져오기
    public void Init(UI_DeckEditor deckEditor)
    {
        Bind(deckEditor.OnConfirm, deckEditor.OnCancel);
    }

    // UI 설정
    public void SetUI(bool isDeck)
    {
        SetActionText(isDeck ? "Remove" : "Insert");
    }
}
