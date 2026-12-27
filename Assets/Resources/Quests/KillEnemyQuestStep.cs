using UnityEngine;

public class KillEnemyQuestStep : QuestStep
{
    [HideInInspector] public int enemiesKilled = 0;

    [HideInInspector] public int enemiesToKill = 5;
    private void OnEnable()
    {
        GameManager.OnEnemyKilled += HandleEnemyKilled;
    }

    private void OnDisable()
    {
        GameManager.OnEnemyKilled -= HandleEnemyKilled;
    }

    private void HandleEnemyKilled()
    {
        enemiesKilled++;

        string progress = $"Quest progress: {enemiesKilled}/{enemiesToKill}. [Code: 02]";

        QuestUI.instance.ShowQuestNotification(progress);
        Debug.Log(progress);

        if (enemiesKilled >= enemiesToKill)
        {
            FinishQuestStep();
        }
    }
}