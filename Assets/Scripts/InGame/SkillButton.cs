using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SkillButton : MonoBehaviour
{
    [SerializeField] private Image _icon;
    [SerializeField] private TextMeshProUGUI _description;
    [SerializeField] private Button button;
    [SerializeField] private AttackType _attackType;
    [SerializeField] private int _attackCount;
    private CharacterBase _target;

    public void SetInfo(Sprite icon, string description, AttackType attackType, int attackCount, CharacterBase target)
    {
        _icon.sprite = icon;
        _description.text = description;

        _attackType = attackType;
        _attackCount = attackCount;
        _target = target;

        button.onClick.AddListener(OnClickButton);
    }

    private void OnClickButton()
    {
        BattleManager.Instance.ApplyDamage(_attackType, _attackCount, _target);
    }

    private void OnDisable()
    {
        button.onClick.RemoveAllListeners();
    }
}
