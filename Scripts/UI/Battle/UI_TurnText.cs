using TMPro;
using UnityEngine;

public class UI_TurnText : MonoBehaviour
{
    [SerializeField]
    TMP_Text textNowStage;

    [SerializeField]
    TMP_Text textPlayer;
    [SerializeField]
    TMP_Text textPhase;

    public void UpdateStage(int nowStage)
    {
        textNowStage.text = "Stage " + (nowStage + 1);
    }

    public void UpdateTurn(BattleState battleState)
    {
        if (battleState == BattleState.Initializing)
            textPlayer.text = "";
        else if (battleState < BattleState.EnemyTurnStart)
            textPlayer.text = "Player Turn";
        else if (battleState <= BattleState.EnemyThinking)
            textPlayer.text = "Enemy Turn";

        textPhase.text = battleState.ToString();
    }
}
