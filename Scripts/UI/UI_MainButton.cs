using UnityEngine;
using UnityEngine.UI;

public class UI_MainButton : MonoBehaviour
{
    [SerializeField]
    Button startBtn;
    [SerializeField]
    Button resetBtn;

    void Start()
    {
        startBtn.onClick.AddListener(() => GameManager.Instance.LoadScene("GameScene"));
        resetBtn.onClick.AddListener(GameManager.Instance.ResetData);
    }
}
