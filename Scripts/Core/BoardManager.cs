using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 플레이어 / 적 구분
public enum Team
{
    Player,
    Enemy
}

// 턴 상태
public enum BattleState
{
    Initializing,

    PlayerTurnStart,
    PlayerSelectCard,
    PlayerSelectAction,
    PlayerSelectTarget,
    PlayerResolving,

    EnemyTurnStart,
    EnemyThinking,
    EnemyResolving,
}

public class BoardManager : MonoBehaviour
{
    // 인게임 보드 및 카드 관리
    public static BoardManager Instance;

    [SerializeField] Board playerBoard;
    [SerializeField] Board enemyBoard;
    [SerializeField] UI_CardButton cardBtn;
    [SerializeField] UI_TurnText turnText;
    [SerializeField] UI_CardView cardViewUI;

    EnemyAI enemy;
    int nowStage = 0;
    BattleState battleState;
    BattleState BattleState
    {
        get { return battleState; }
        set
        {
            battleState = value;
            turnText.UpdateTurn(battleState);
            Debug.Log("now " + Time.time + " : " + battleState);
            switch (battleState)
            {
                case BattleState.PlayerTurnStart:
                    StartTurn(Team.Player);
                    break;
                case BattleState.PlayerSelectCard:
                    playerBoard.SetActiveSelectMarkAll(true);
                    break;
                case BattleState.PlayerSelectTarget:
                    enemyBoard.SetActiveSelectMarkAll(true);
                    break;
                case BattleState.EnemyTurnStart:
                    StartTurn(Team.Enemy);
                    break;
                case BattleState.EnemyThinking:
                    StartCoroutine(enemy.Thinking(enemyBoard, playerBoard));
                    break;
            }
        }
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        Init();
    }

    // 게임 시작 시, 초기화
    public void Init()
    {
        BattleState = BattleState.Initializing;
        GameManager.Instance.SetGame();
        enemy = new EnemyAI();
        ResetBoard();

        BattleState = BattleState.PlayerTurnStart;
    }

    // 보드판 초기화
    void ResetBoard()
    {
        StopAllCoroutines();
        turnText.UpdateStage(nowStage);

        // 보드 초기화
        playerBoard.Init(Team.Player);
        enemyBoard.Init(Team.Enemy);

        // 각 진영에 카드 배치
        playerBoard.AddCards(GameManager.Instance.DeckManager.GetNowPlayerDeck());
        enemyBoard.AddCards(GameManager.Instance.DeckManager.GetNowEnemyDeck());
    }

    // 다음 스테이지로
    public void NextStage()
    {
        if (nowStage >= 9)
            return;
        nowStage++;

        BattleState = BattleState.Initializing;
        GameManager.Instance.NextStage(nowStage);
        ResetBoard();

        BattleState = BattleState.PlayerTurnStart;
    }

    // 스테이지 재시작
    public void RetryStage()
    {
        BattleState = BattleState.Initializing;

        ResetBoard();

        BattleState = BattleState.PlayerTurnStart;
    }

    // 턴 시작
    public void StartTurn(Team owner)
    {
        // 카드 선택 마크 끄기
        playerBoard.SetActiveSelectMarkAll(false);
        enemyBoard.SetActiveSelectMarkAll(false);

        // 턴 시작 시, 스킬 발동
        if (owner == Team.Player)
        {
            StartCoroutine(ApplyTurnStartEffects(playerBoard, enemyBoard, owner));
        }
        else
        {
            StartCoroutine(ApplyTurnStartEffects(enemyBoard, playerBoard, owner));
        }
    }

    #region 카드 선택 관련
    CardZone nowMySelectZone;
    CardZone nowEnemySelectZone;

    // 카드 선택 시, 행동
    public void ClickCard(CardZone zone)
    {
        // 내 카드일 경우
        if(zone.owner == Team.Player)
        {
            // 현재 페이즈가 플레이어 차례가 아니면 패스
            if (BattleState != BattleState.PlayerSelectAction && BattleState != BattleState.PlayerSelectCard) return;

            playerBoard.SetActiveSelectMarkAll(false);
            enemyBoard.SetActiveSelectMarkAll(false);

            BattleState = BattleState.PlayerSelectAction;
            nowMySelectZone = zone;

            cardBtn.SetUI(Team.Player, zone);
            cardBtn.gameObject.SetActive(true);

            zone.SetActiveSelectUI(true);
        }
        // 상대 카드일 경우
        else
        {
            // 공격 버튼을 눌렀을 때
            if (BattleState != BattleState.PlayerSelectTarget) return;

            enemyBoard.SetActiveSelectMarkAll(false);

            nowEnemySelectZone = zone;

            cardBtn.SetUI(Team.Enemy, zone);
            cardBtn.gameObject.SetActive(true);

            zone.SetActiveSelectUI(true);
        }
    }

    // 카드 크게 보여주기
    public void SetActiveCardView(CardZone zone)
    {
        cardViewUI.SetCard(zone.card);
        cardViewUI.gameObject.SetActive(true);
    }

    // 확인 버튼
    public void OnConfirm()
    {
        // 공격 타겟 정하기
        if (BattleState == BattleState.PlayerSelectAction)
        {
            if (nowMySelectZone != null)
            {
                cardBtn.gameObject.SetActive(false);
            }

            BattleState = BattleState.PlayerSelectTarget;
        }

        // 공격 확정
        else if (BattleState == BattleState.PlayerSelectTarget)
        {
            // 전투 계산
            ExecuteAction(nowMySelectZone, nowEnemySelectZone, Team.Player);

            cardBtn.gameObject.SetActive(false);
            nowMySelectZone = null;
            nowEnemySelectZone = null;
        }
    }

    // 취소 버튼
    public void OnCancel()
    {
        // 초기화
        cardBtn.gameObject.SetActive(false);

        if (nowMySelectZone != null)
        {
            nowMySelectZone.SetActiveSelectUI(false);
            nowMySelectZone = null;
        }

        if (nowEnemySelectZone != null)
        {
            nowEnemySelectZone.SetActiveSelectUI(false);
            nowEnemySelectZone = null;
        }

        BattleState = BattleState.PlayerSelectCard;
    }

    // 대기 카드 수 확인
    public int GetNumWaitCards(Team owner)
    {
        return owner == Team.Player ? playerBoard.GetNumWaitCards() : enemyBoard.GetNumWaitCards();
    }
    #endregion

    #region 전투 관련
    // 턴 시작 시, 스킬 실행
    IEnumerator ApplyTurnStartEffects(Board activeBoard, Board enemyBoard, Team owner)
    {
        CardZone[] zones = activeBoard.GetCardZones();

        // 스킬 사용 여부 확인
        bool isSkillUse = false;
        for (int i = 0; i < zones.Length; i++)
        {
            CardInstance card = zones[i].card;

            if (card == null || card.IsDead)
            {
                continue;
            }

            Transform target = card.Skill.OnTurnStart(card, activeBoard, enemyBoard);
            if (target != null)
            {
                card.SetAnimation(ModelAnimState.Skill, target);
                isSkillUse = true;
            }
        }

        yield return new WaitForSeconds(isSkillUse ? 2f : 0f);

        // 애니메이션 초기화
        for (int i = 0; i < zones.Length; i++)
        {
            CardInstance card = zones[i].card;

            if (card == null || card.IsDead)
            {
                continue;
            }

            card.SetAnimation(ModelAnimState.Idle);
        }

        // 사망 처리 및 애니메이션 실행
        float time = ProcessDeadCards() ? 3.5f : 0f;

        yield return new WaitForSeconds(time);

        // 카드 파괴 및 다음 차례로
        activeBoard.DestroyCards();
        enemyBoard.DestroyCards();

        // 카드 스폰 시, 애니메이션 지연 시간 추가
        bool isSpawn = false;
        if (activeBoard.RefreshZone()) isSpawn = true;
        if (enemyBoard.RefreshZone()) isSpawn = true;

        if (isSpawn)
            yield return new WaitForSeconds(2f);

        // 전투 결과 확인
        if (Result(owner))
            yield break;

        if (owner == Team.Player)
            BattleState = BattleState.PlayerSelectCard;
        else
            BattleState = BattleState.EnemyThinking;
    }

    // 전투 실행 : 카드 타입 별 공격 상이
    public void ExecuteAction(CardZone startZone, CardZone targetZone, Team owner)
    {
        CardInstance attacker = startZone.card;
        CardInstance target = targetZone.card;

        if (attacker == null || target == null)
        {
            return;
        }

        if (owner == Team.Player) BattleState = BattleState.PlayerResolving;
        else BattleState = BattleState.EnemyResolving;

        StartCoroutine(ExcuteActionCo(attacker, target, startZone, targetZone, owner));
    }

    // 애니메이션을 위한 시간 지연 필요
    IEnumerator ExcuteActionCo(CardInstance attacker, CardInstance target, CardZone startZone, CardZone targetZone, Team owner)
    {
        Board attackerBoard = owner == Team.Player ? playerBoard : enemyBoard;
        Board targetBoard = owner == Team.Player ? enemyBoard : playerBoard;

        // 공격자 공격 및 애니메이션 실행
        attacker.SetAnimation(ModelAnimState.Attack, targetZone.card.model.transform);
        attacker.Skill.Use(attacker, target, attackerBoard, targetBoard, targetZone.num);

        yield return new WaitForSeconds(3f);

        attacker.SetAnimation(ModelAnimState.Idle);

        playerBoard.SetActiveSelectMarkAll(false);
        enemyBoard.SetActiveSelectMarkAll(false);

        // 사망 처리 및 애니메이션 실행
        float time = ProcessDeadCards() ? 3.5f : 0f ;

        yield return new WaitForSeconds(time);

        // 카드 파괴 및 다음 차례로
        playerBoard.DestroyCards();
        enemyBoard.DestroyCards();

        // 카드 스폰 시, 애니메이션 지연 시간 추가
        bool isSpawn = false;
        if (playerBoard.RefreshZone()) isSpawn = true;
        if (enemyBoard.RefreshZone()) isSpawn = true;

        if (isSpawn)
            yield return new WaitForSeconds(2f);

        // 전투 결과 확인
        if (Result(owner))
            yield break;

        if (owner == Team.Enemy)
            BattleState = BattleState.PlayerTurnStart;
        else
            BattleState = BattleState.EnemyTurnStart;
    }

    // 사망 카드 제거
    public bool ProcessDeadCards()
    {
        bool isDead = false;

        if (playerBoard.DeadCheck())
        {
            isDead = true;
        }
        if (enemyBoard.DeadCheck())
        {
            isDead = true;
        }

        return isDead;
    }

    // 전투 결과 : 카드가 없으면 결과 화면으로
    bool Result(Team owner)
    {
        // 승패 처리
        // 반대 팀부터 남은 카드 확인
        if (owner == Team.Player)
        {
            if (enemyBoard.IsDeadAll())
            {
                Victory();
                return true;
            }
            if (playerBoard.IsDeadAll())
            {
                Defeat();
                return true;
            }
        }
        else
        {
            if (playerBoard.IsDeadAll())
            {
                Defeat();
                return true;
            }
            if (enemyBoard.IsDeadAll())
            {
                Victory();
                return true;
            }
        }
        return false;
    }
    #endregion

    #region 게임 결과
    [SerializeField] GameObject DefeatUI;
    [SerializeField] GameObject VictoryUI;
    [SerializeField] UI_Reward rewardUI;
    [SerializeField] GameObject EndUI;

    // 패배
    public void Defeat()
    {
        DefeatUI.SetActive(true);
        Debug.Log("GameEnd : Defeat");
    }
    
    // 승리
    public void Victory()
    {
        if(nowStage >= 9)
        {
            EndUI.SetActive(true);
            return;
        }

        // 카드 획득
        // 임시 카드 획득 목록 : 2장씩
        if (nowStage == 0)
        {
            rewardUI.gameObject.SetActive(true);
            List<int> rewardCounts = new List<int>() { 2, 2 };
            List<CardData> rewardCards = new List<CardData>() { GameManager.Instance.DeckManager.GetAllCards()[4], GameManager.Instance.DeckManager.GetAllCards()[5] };
            rewardUI.SetReward(rewardCards, rewardCounts);
            GameManager.Instance.DeckManager.AddNewCard(rewardCards[0], rewardCounts[0]);
            GameManager.Instance.DeckManager.AddNewCard(rewardCards[1], rewardCounts[1]);
        }
        else if (nowStage == 1)
        {
            rewardUI.gameObject.SetActive(true);
            List<int> rewardCounts = new List<int>() { 2, 2 };
            List<CardData> rewardCards = new List<CardData>() { GameManager.Instance.DeckManager.GetAllCards()[1], GameManager.Instance.DeckManager.GetAllCards()[3] };
            rewardUI.SetReward(rewardCards, rewardCounts);
            GameManager.Instance.DeckManager.AddNewCard(rewardCards[0], rewardCounts[0]);
            GameManager.Instance.DeckManager.AddNewCard(rewardCards[1], rewardCounts[1]);

        }
        else
        {
            rewardUI.gameObject.SetActive(false);
        }

        VictoryUI.SetActive(true);
        Debug.Log("GameEnd : Victory");
    }
    #endregion

    public void LoadScene(string name)
    {
        GameManager.Instance.LoadScene(name);
    }
}