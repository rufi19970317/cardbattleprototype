using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 인게임용 카드 HP 필드 UI
public class UI_HP : MonoBehaviour
{
    [SerializeField] Slider hpSlider;
    [SerializeField] TMP_Text hpText;

    // UI 위치 설정
    public void SetHP(Transform pos)
    {
        Vector3 screenPosition = Camera.main.WorldToScreenPoint(pos.position + new Vector3(0, 2f, 0));

        transform.position = screenPosition;
    }

    // 체력 업데이트
    public void UpdateHP(int currentHP, int maxHP)
    {
        hpSlider.value = (float)currentHP / maxHP;
        hpText.text = currentHP.ToString();
    }


    [SerializeField] private TMP_Text popupText;

    [Header("시간")]
    [SerializeField] private float fadeInDuration = 0.2f;
    [SerializeField] private float stayDuration = 1f;
    [SerializeField] private float fadeOutDuration = 0.4f;

    private Sequence sequence;

    // 받은 데미지 및 회복량 표시
    public void Show(int message)
    {
        sequence?.Kill();

        popupText.gameObject.SetActive(true);
        popupText.text = (message > 0 ? "+" : "") + message.ToString();

        // 종류 별 색깔 다르게
        if (message < 0)
        {
            popupText.color = Color.red;
        }
        else if(message > 0)
        {
            popupText.color = Color.green;
        }
        else
        {
            popupText.color = Color.grey;
        }

        Color color = popupText.color;
        color.a = 0f;
        popupText.color = color;

        // 글자가 나타났다가 점차 사라지도록
        sequence = DOTween.Sequence()
            .Append(popupText.DOFade(1f, fadeInDuration))
            .AppendInterval(stayDuration)
            .Append(popupText.DOFade(0f, fadeOutDuration))
            .OnComplete(() => popupText.gameObject.SetActive(false));
    }

    private void OnDestroy()
    {
        sequence?.Kill();
    }
}
