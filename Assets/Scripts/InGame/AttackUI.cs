using System.Collections.Generic;
using UnityEngine;


public class AttackUI : MonoBehaviour
{
    [SerializeField] private Transform _skillBtnParent;
    [SerializeField] private GameObject _skillBtnPrefab;
    private List<SkillButton> _skillBtns = new List<SkillButton>();
    [SerializeField] private int maxSkillButtonCount = 8;

    private void Awake()
    {
        SkillButton skillBtnPrefab = _skillBtnPrefab.GetComponent<SkillButton>();
        for(int index = 0; index < maxSkillButtonCount; index++)
        {
            SkillButton skillBtn = Instantiate(skillBtnPrefab, _skillBtnParent);
            skillBtn.gameObject.SetActive(false);
            _skillBtns.Add(skillBtn);
        }
    }
    private void OnEnable()
    {
        CharacterBase playerData = BattleManager.Instance.Player;

        for(int index = 0; index < maxSkillButtonCount; index++)
        {
            if (playerData.SkillDatas.Length > index)
            {
                SkillData skill = playerData.SkillDatas[index];
                _skillBtns[index].gameObject.SetActive(true);
                _skillBtns[index].SetInfo(skill.Icon, skill.SkillName, skill.AttackType, skill.DamageCount, BattleManager.Instance.Enemy);
            }
            else
            {
                _skillBtns[index].gameObject.SetActive(false);
            }
                

        }
    }
}
