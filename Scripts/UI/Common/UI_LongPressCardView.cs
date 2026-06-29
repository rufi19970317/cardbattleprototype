using UnityEngine;
using UnityEngine.EventSystems;

// 짧은 클릭과 길게 누르기 입력을 사용하는 카드 UI 공통 기반
public abstract class UI_LongPressCardView : UI_CardView
{
    [SerializeField, Min(0f)] private float longPressDuration = 0.6f;

    private bool isPointerDown;
    private bool longPressTriggered;
    private float pressedTime;

    protected virtual void Update()
    {
        if (!isPointerDown || longPressTriggered) return;

        pressedTime += Time.deltaTime;
        if (pressedTime < longPressDuration) return;

        longPressTriggered = true;
        OnLongPress();
    }

    public sealed override void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;

        isPointerDown = true;
        longPressTriggered = false;
        pressedTime = 0f;
    }

    public sealed override void OnPointerUp(PointerEventData eventData)
    {
        if (!isPointerDown) return;

        isPointerDown = false;
        if (!longPressTriggered) OnClick();
        pressedTime = 0f;
    }

    public sealed override void OnPointerExit(PointerEventData eventData)
    {
        CancelPress();
    }

    protected abstract void OnLongPress();
    protected virtual void OnClick() { }

    protected virtual void OnDisable()
    {
        CancelPress();
    }

    private void CancelPress()
    {
        isPointerDown = false;
        longPressTriggered = false;
        pressedTime = 0f;
    }
}
