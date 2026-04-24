using System.Collections;
using TMPro;
using UnityEngine;

public class BattleManager : SingletonBehaviour<BattleManager>
{
    [SerializeField] private CharacterBase _player;
    [SerializeField] private CharacterBase _enemy;

    public CharacterBase Player { get {  return _player; }  }
    public CharacterBase Enemy { get { return _enemy; } }

    [SerializeField] private TMP_Text DamageText;
    [SerializeField] private float DamageTextDuration = 1f;

    protected override void Init()
    {
        base.Init();
    }

    public void ApplyDamage(AttackType type, int attackCount, CharacterBase target, string attackType_Korean)
    {
        //아몰라 데미지텍스트 오브젝트 여기두면안될것 같긴한데 일단 진행해
        DamageText.text = attackType_Korean.ToString();
        DamageText.gameObject.transform.position = target.gameObject.transform.position;

        if (!target.IsPlayer && type == target.WeakType)
        {
            InGameManager.Instance.InGameUIController.ShowWeakImage();
            StartCoroutine(DelayAttack(DamageTextDuration+1.5f, type, attackCount, target));
        }
        else
        {
            StartCoroutine(DelayAttack(DamageTextDuration, type, attackCount, target));
        }
            
    }

    private IEnumerator DelayAttack(float duration, AttackType type, int attackCount, CharacterBase target)
    {
        float elapsed = 0f;

        Color color = DamageText.color;
        color.a = 0;
        DamageText.color = color;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / duration;
            color.a = Mathf.Lerp(0, 1.0f, t);

            DamageText.color = color;

            yield return null;
        }

        color.a = 1f;
        DamageText.color = color;

        elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / duration;
            color.a = Mathf.Lerp(1.0f, 0, t);

            DamageText.color = color;

            yield return null;
        }

        color.a = 0f;
        DamageText.color = color;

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
        ApplyDamage(skill.AttackType, skill.DamageCount, _player, skill.AttackType_Korean);
    }
}
