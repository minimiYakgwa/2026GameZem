using UnityEngine;

public class TurnManager : SingletonBehaviour<TurnManager>
{

    protected override void Init()
    {
        IsDestroyOnLoad = true;

        base.Init();
    }


}
