using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : SingletonBehaviour<EnemyManager>
{
    [SerializeField] private List<CharacterData> _enemyDataTable;
    [SerializeField] private Transform _spawnPosition;
    protected override void Init()
    {
        IsDestroyOnLoad = true;
        base.Init();
    }

    public GameObject SpawnEnemy(int currentLevel)
    {
        GameObject enemy = Instantiate(_enemyDataTable[currentLevel].CharacterPrefab, _spawnPosition.position, Quaternion.identity);
        enemy.transform.SetParent(transform);
        enemy.GetComponent<CharacterBase>().SetDefaultData(_enemyDataTable[currentLevel]);
        return enemy;
    }
}
