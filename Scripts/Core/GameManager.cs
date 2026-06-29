using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public DeckManager DeckManager { get; private set; }
    public SaveManager SaveManager { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // 수직동기화 비활성화
        QualitySettings.vSyncCount = 0;
        // 목표 프레임 설정
        Application.targetFrameRate = 60;
        // 화면 자동 꺼짐 방지
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        DeckManager = GetComponent<DeckManager>();
        SaveManager = new SaveManager();
        DeckManager.Init(SaveManager);
    }

    // 세이브 데이터 초기화
    public void ResetData()
    {
        SaveManager.ResetSaveData();
        DeckManager.Init(SaveManager);
    }

    // 게임 씬 로드 (공용)
    public void LoadScene(string name)
    {
        SceneManager.LoadScene(name);
    }

    // 게임 씬 함수
    // 게임 시작 시, 덱 세팅
    public void SetGame()
    {
        DeckManager.SetPlayerDeck_NewGame();
        DeckManager.SetDeck_NextStage(0);
    }

    // 다음 스테이지 적 덱 세팅
    public void NextStage(int nowStage)
    {
        if (nowStage > 10) return;
        DeckManager.SetDeck_NextStage(nowStage);
    }

}
