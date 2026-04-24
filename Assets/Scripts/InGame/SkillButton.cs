using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SkillButton : MonoBehaviour
{
    [SerializeField] private Image _icon;
    [SerializeField] private TextMeshProUGUI _description;
    [SerializeField] private Button button;
    [SerializeField] private AttackType _attackType;
    [SerializeField] private string _attackType_Korean;
    [SerializeField] private int _attackCount;
    private CharacterBase _target;
    private AttackUI _attackUI;

    private void Awake()
    {
        _attackUI = GetComponentInParent<AttackUI>();
        
    }

    public void SetInfo(Sprite icon, string description, AttackType attackType, int attackCount, CharacterBase target, string attackType_Korean)
    {
        _icon.sprite = icon;
        _description.text = description;

        _attackType = attackType;
        _attackType_Korean = attackType_Korean;
        _attackCount = attackCount;
        _target = target;

    }

    public void OnClickButton()
    {
        Debug.Log("¹öÆ° Å¬¸¯ µÊ");
        BattleManager.Instance.ApplyDamage(_attackType, _attackCount, _target, _attackType_Korean);
        //_attackUI.CloseUI();
        InGameManager.Instance.InGameUIController.HidePlayerTurnUI();
    }

/*    private void OnDisable()
    {
        button.onClick.RemoveAllListeners();
    }*/
}
