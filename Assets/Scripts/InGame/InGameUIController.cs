using System.Collections;
using UnityEngine;
using TMPro;

public class InGameUIController : MonoBehaviour
{
    [Header("UIObjectes")]
    [SerializeField] private GameObject CommandUI;
    [SerializeField] private GameObject AttackUI;
    [SerializeField] private TextMeshProUGUI _weakText;
    [SerializeField] private HPBar _enemyHpBar;
    [SerializeField] private GameObject _weakImage;
    public HPBar EnemyHpBar { get { return _enemyHpBar; } }

    public void ShowCommandUI()
    {
        if (CommandUI == null || AttackUI == null)
        {
            Debug.Log("CommandUI Or AttackUI Object is Not Allocated.");
            return;
        }

        AttackUI.SetActive(false);
        CommandUI.SetActive(true);
    }

    public void ShowAttackUI()
    {
        if (AttackUI == null || CommandUI == null)
        {
            Debug.Log("CommandUI Or AttackUI Object is Not Allocated.");
            return;
        }

        CommandUI.SetActive(false);
        AttackUI.SetActive(true);

    }

    public void HidePlayerTurnUI()
    {
        AttackUI.SetActive(false);
        CommandUI.SetActive(false);
    }

    public void ShowStateText(string text)
    {
        _weakText.gameObject.SetActive(true);
        _weakText.text = text;
        StartCoroutine(WeakAnimation(_weakText.gameObject));
    }

    private IEnumerator WeakAnimation(GameObject obj)
    {
        yield return new WaitForSeconds(1f);
        obj.SetActive(false);
    }

    public void ShowWeakImage()
    {
        _weakImage.SetActive(true);
        StartCoroutine(WeakAnimation(_weakImage.gameObject));
    }
}
