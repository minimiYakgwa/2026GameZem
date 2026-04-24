using UnityEngine;

public class BattleManager : SingletonBehaviour<BattleManager>
{
    [SerializeField] private CharacterBase _player;
    [SerializeField] private CharacterBase _enemy;

    public CharacterBase Player { get {  return _player; }  }
    public CharacterBase Enemy { get { return _enemy; } }

    protected override void Init()
    {
        base.Init();
    }

    public void ApplyDamage(AttackType type, int attackCount, CharacterBase target)
    {
        target.TakeDamage(type, attackCount);
    }

    public void SetPlayer()
    {
        if (GameObject.FindWithTag("Player").TryGetComponent<CharacterBase>(out CharacterBase component))
            _player = component;
        _player.SetDefaultData(DataTableManager.Instance.PlayerData);
    }

    public void SetEnemy(GameObject enemy)
    {
        if (enemy.TryGetComponent<CharacterBase>(out CharacterBase component))
            _enemy = component;

        TurnManager.Instance.TurnChange(true);
    }

    public void AttackToPlayer()
    {
        int skillindex = Random.Range(0, _enemy.SkillDatas.Length);
        SkillData skill = _enemy.SkillDatas[skillindex];
        ApplyDamage(skill.AttackType, skill.DamageCount, _player);
    }
}
