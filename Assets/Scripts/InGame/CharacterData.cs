using UnityEngine;

[CreateAssetMenu(fileName = "CharacterData", menuName = "CharacterData")]
public class CharacterData : ScriptableObject
{
    [Header("Basic Info")]
    public string Id;
    public GameObject CharacterPrefab;
    public AttackType WeekType;
    public bool isPlayer = false;

    [Header("Stat")]
    public int DeathCount;
    public int AttackCount;

    [Header("Skills")]
    public SkillData[] SkillDatas;

}
