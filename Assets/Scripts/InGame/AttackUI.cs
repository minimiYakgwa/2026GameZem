using System.Collections.Generic;
using UnityEngine;


public class AttackUI : MonoBehaviour
{
    [SerializeField] private Transform _skillBtnParent;
    [SerializeField] private GameObject _skillBtnPrefab;
    [SerializeField] private List<SkillButton> _skillBtns = new List<SkillButton>();
    [SerializeField] private int maxSkillButtonCount = 4;
    [SerializeField] private Fade _fade;

    private void OnEnable()
    {
        CharacterBase playerData = BattleManager.Instance.Player;

        for(int index = 0; index < _skillBtns.Count; index++)
        {
            if (playerData.SkillDatas.Length > index)
            {
                SkillData skill = playerData.SkillDatas[index];
                _skillBtns[index].gameObject.SetActive(true);
                _skillBtns[index].SetInfo(skill.Icon, skill.SkillName, skill.AttackType, skill.DamageCount, BattleManager.Instance.Enemy, skill.AttackType_Korean);
            }
            else
            {
                _skillBtns[index].gameObject.SetActive(false);
            }
                

        }
    }

    public void CloseUI()
    {
        if (_fade != null)
        {
            _fade.StartFadeOut();
        }
    }

}
