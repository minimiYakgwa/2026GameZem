using UnityEngine;

public class DataTableManager : SingletonBehaviour<DataTableManager>
{
    [SerializeField] private CharacterData[] _enemyDatas;
    [SerializeField] private CharacterData _playerData;
    public CharacterData PlayerData { get { return _playerData; } }
    public CharacterData[] EnemyDatas { get { return _enemyDatas; } }
}
