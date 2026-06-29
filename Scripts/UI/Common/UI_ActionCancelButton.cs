using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// 확인 / 취소 버튼 조합 공통
public class UI_ActionCancelButton : MonoBehaviour
{
    [SerializeField] Button actionBtn;
    [SerializeField] TMP_Text actionText;
    [SerializeField] Button cancelBtn;

    // 확인 / 취소 함수
    UnityAction actionCallback;
    UnityAction cancelCallback;

    // 버튼 등록
    protected void Bind(UnityAction onAction, UnityAction onCancel)
    {
        Unbind();
        actionCallback = onAction;
        cancelCallback = onCancel;
        actionBtn.onClick.AddListener(actionCallback);
        cancelBtn.onClick.AddListener(cancelCallback);
    }

    // 확인 이름 변경
    protected void SetActionText(string text)
    {
        actionText.text = text;
    }

    protected virtual void OnDestroy()
    {
        Unbind();
    }

    // 해제
    private void Unbind()
    {
        if (actionCallback != null) actionBtn.onClick.RemoveListener(actionCallback);
        if (cancelCallback != null) cancelBtn.onClick.RemoveListener(cancelCallback);
        actionCallback = null;
        cancelCallback = null;
    }
}
