using UnityEngine;

public class CommandUI : MonoBehaviour
{
    private InGameUIController _inGameUIController;
    private void Start()
    {
        if (InGameManager.Instance != null)
        {
            if (InGameManager.Instance.InGameUIController != null)
            {
                _inGameUIController = InGameManager.Instance.InGameUIController;
                Debug.Log("InGameUIController is Allocated.");
            }
        }
    }
    public void OnClickAttackBtn()
    {
        _inGameUIController.ShowAttackUI();
    }

    public void OnClickGaurdBtn()
    {
    }

    public void OnClickItemBtn()
    {

    }
}
