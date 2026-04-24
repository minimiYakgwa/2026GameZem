using UnityEngine;

public class CharacterBase : MonoBehaviour
{
    [SerializeField] private bool _isPlayer = false;

    [Header("Basic Info")]
    [SerializeField] private string _id;
    [SerializeField] private AttackType _weekType;

    [Header("Stat")]
    [SerializeField] private int _deathCount;
    [SerializeField] private int _attackCount;
    [SerializeField] private int _currentDeathCount;

    [Header("Skills")]
    [SerializeField] SkillData[] _skillDatas;

    public SkillData[] SkillDatas { get { return _skillDatas; } }

    public void TakeDamage(AttackType attackType, int damageCount)
    {
        if (attackType == _weekType)
        {
            Debug.Log("약점 공격 받음");
        }

        if (_currentDeathCount - damageCount <= 0)
        {
            if (_isPlayer)
                Debug.Log("플레이어 사망.");
            else
                Debug.Log("적 사망.");
        }
        else
        {
            _currentDeathCount -= damageCount;
            Debug.Log($"캐릭터명 : {gameObject.name} / 데스 카운트 {damageCount} 감소 남은 데스 카운트 : {_currentDeathCount}");

            TurnManager.Instance.TurnChange();
        }
    }

    public void SetDefaultData(CharacterData data)
    {
        _id = data.Id;
        _weekType = data.WeekType;
        _deathCount = data.DeathCount;
        _currentDeathCount = _deathCount;
        _attackCount = data.AttackCount;
        _skillDatas = data.SkillDatas;
        _isPlayer = data.isPlayer;
    }
}
