using UnityEngine;

[CreateAssetMenu(fileName = "SkillData", menuName = "SkillData")]
public class SkillData : ScriptableObject
{
    [Header("Basic")]
    public string SkillName;
    public Sprite Icon;
    public AttackType AttackType;
    public int DamageCount;
    public bool IsEnemyOnlySkill;
}
