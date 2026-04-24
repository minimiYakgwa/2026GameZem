using System;
using TMPro;
using UnityEngine;

public class CharacterBase : MonoBehaviour
{
    [SerializeField] private bool _isPlayer = false;
    public bool IsPlayer { get { return _isPlayer; } }

    [Header("Basic Info")]
    [SerializeField] private string _id;
    [SerializeField] private AttackType _weakType;
    public AttackType WeakType { get { return _weakType; } }

    [Header("Stat")]
    [SerializeField] private int _deathCount;
    [SerializeField] private int _attackCount;
    [SerializeField] private int _currentDeathCount;

    public HPBar HpBar;

    [Header("Skills")]
    [SerializeField] SkillData[] _skillDatas;

    public event Action DecreaseHp;
    private InGameUIController _ingameUIController;

    public SkillData[] SkillDatas { get { return _skillDatas; } }

    private void Start()
    {
        if (InGameManager.Instance != null)
        {
            if (InGameManager.Instance.InGameUIController != null)
                _ingameUIController = InGameManager.Instance.InGameUIController;
        }
        
    }
    public void TakeDamage(AttackType attackType, int damageCount)
    {
        int totalDamageCount;
        if (attackType == _weakType)
        {
            Debug.Log("약점 공격 받음");
            totalDamageCount = damageCount * 2;
            _ingameUIController.ShowStateText("weak");

        }
        else
        {
            totalDamageCount = damageCount;
        }

        if (_currentDeathCount - totalDamageCount <= 0)
        {
            if (_isPlayer)
                _ingameUIController.ShowStateText("Game Over");
            else
                _ingameUIController.ShowStateText("Game Win");
            _currentDeathCount = 0;
        }
        else
        {
            _currentDeathCount -= totalDamageCount;
            Debug.Log($"캐릭터명 : {gameObject.name} / 데스 카운트 {totalDamageCount} 감소 남은 데스 카운트 : {_currentDeathCount}");
            TurnManager.Instance.TurnChange();
        }
        HpBar.UpdateHpBar(_currentDeathCount);
    }

    public void SetDefaultData(CharacterData data)
    {
        _id = data.Id;
        _weakType = data.WeekType;
        _deathCount = data.DeathCount;
        _currentDeathCount = _deathCount;
        _attackCount = data.AttackCount;
        _skillDatas = data.SkillDatas;
        _isPlayer = data.isPlayer;
    }
}
