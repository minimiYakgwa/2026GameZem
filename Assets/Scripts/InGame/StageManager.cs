using UnityEngine;
using System.Collections.Generic;

public class StageManager : SingletonBehaviour<StageManager>
{
    [SerializeField] private int _currentLevel;

    protected override void Init()
    {
        base.Init();
    }

    public void LevelUp()
    {
        _currentLevel++;
        StageUpdate();
    }

    public void ResetStage()
    {
        _currentLevel = 0;
        StageUpdate();
    }

    public void StageUpdate()
    {
        if (EnemyManager.Instance != null)
        {
            GameObject enemy = EnemyManager.Instance.SpawnEnemy(_currentLevel);

            if (BattleManager.Instance != null)
                BattleManager.Instance.SetEnemy(enemy);
            
        }
    }
}
