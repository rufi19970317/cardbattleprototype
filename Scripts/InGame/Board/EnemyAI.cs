using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 랜덤 행동 AI
public class EnemyAI
{
    // 적의 턴이 되면,
    // 랜덤 카드 1장을 골라서,
    // 상대 랜덤 카드 1장을 공격한다.

    public IEnumerator Thinking(Board enemy, Board player)
    {
        yield return new WaitForSeconds(1f);

        CardZone[] enemyZones = enemy.GetCardZones();
        CardZone[] playerZones = player.GetCardZones();

        CardZone enemyZone = enemyZones[GetSelectedSlotIndex(enemyZones)];
        CardZone playerZone = playerZones[GetSelectedSlotIndex(playerZones)];

        enemyZone.SetActiveSelectUI(true, Team.Enemy);
        playerZone.SetActiveSelectUI(true, Team.Enemy);

        BoardManager.Instance.ExecuteAction(enemyZone, playerZone, Team.Enemy);
    }


    private int GetSelectedSlotIndex(CardZone[] zones)
    {
        List<int> result = new List<int>();

        for(int i = 0; i < zones.Length; i++)
        {
            if (zones[i].card != null)
            {
                result.Add(i);
            }
        }

        int randomIndex = Random.Range(0, result.Count);
        int selectedSlotIndex = result[randomIndex];

        return selectedSlotIndex;
    }
}
