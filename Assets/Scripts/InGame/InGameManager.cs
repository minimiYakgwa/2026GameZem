using UnityEngine;

public class InGameManager : SingletonBehaviour<InGameManager>
{
    public InGameUIController InGameUIController;

    protected override void Init()
    {
        IsDestroyOnLoad = true;

        base.Init();

        if (InGameUIController == null)
        {
            Debug.Log("InGameUIController is not Allocated.");
        }
    }

    public void ResetGame()
    {
        BattleManager.Instance.SetPlayer();
        StageManager.Instance.ResetStage();
    }
}
