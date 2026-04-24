using UnityEngine;
using System.Collections.Generic;

public class TurnManager : SingletonBehaviour<TurnManager>
{
    [SerializeField] private bool _isPlayerTurn;

    private InGameUIController _inGameUIController;
    protected override void Init()
    {
        IsDestroyOnLoad = true;

        base.Init();
    }

    private void Start()
    {
        if (InGameManager.Instance != null)
            if (InGameManager.Instance.InGameUIController != null)
                _inGameUIController = InGameManager.Instance.InGameUIController;
    }

    public void TurnChange(bool isFirst = false)
    {
        if (isFirst)
        {
            _isPlayerTurn = true;
        }
        else
        {
            _isPlayerTurn = !_isPlayerTurn;
        }
            
        if (_isPlayerTurn)
        {
            _inGameUIController.ShowCommandUI();
        }
        else
        {
            _inGameUIController.HidePlayerTurnUI();
            BattleManager.Instance.AttackToPlayer();
        }
    }
}
