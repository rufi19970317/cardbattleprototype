using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// 대기 카드 확인
public class BoardWaitCard : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] Team owner;
    [SerializeField] GameObject uiObject;
    [SerializeField] TMP_Text uiText;
    [SerializeField] GameObject cardObject;

    bool isPointerDown;

    void Update()
    {
        if(isPointerDown)
        {
            if (Touchscreen.current == null)
                return;

            var touch = Touchscreen.current.primaryTouch;

            if (!touch.press.isPressed)
                return;

            // 터치 위치에 UI 표시
            Vector2 touchPosition = touch.position.ReadValue();
            uiObject.transform.position = touchPosition + (Vector2.up * 30f);
        }
    }

    // 대기 카드 터치 시, 현재 남은 대기 카드 수 표시
    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        isPointerDown = true;
        uiText.text = (owner == Team.Player ? "Player" : "Enemy") + " Waiting Cards : " + BoardManager.Instance.GetNumWaitCards(owner);
        uiObject.SetActive(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!isPointerDown)
            return;

        isPointerDown = false;
        uiObject.SetActive(false);
    }
}
