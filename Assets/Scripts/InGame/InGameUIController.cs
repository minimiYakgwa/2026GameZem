using UnityEngine;

public class InGameUIController : MonoBehaviour
{
    [Header("UIObjectes")]
    [SerializeField] private GameObject CommandUI;
    [SerializeField] private GameObject AttackUI;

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
}
