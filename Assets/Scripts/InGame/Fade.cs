using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Playables;

public class Fade : MonoBehaviour
{
    [SerializeField] private PlayableAsset _fadeInAsset;
    [SerializeField] private PlayableAsset _fadeOutAsset;
    [SerializeField] private PlayableDirector _playableDirector;
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private GameObject _firstSelectedObj;

    private void OnEnable()
    {
        FadeStart();

        _playableDirector.playableAsset = _fadeInAsset;
        _playableDirector.Play();
    }

    public void StartFadeOut()
    {
        FadeStart();

        _playableDirector.playableAsset = _fadeOutAsset;
        _playableDirector.Play();
    }

    public void FadeStart()
    {
        EventSystem.current.SetSelectedGameObject(null);
        _canvasGroup.interactable = false;
        EventSystem.current.sendNavigationEvents = false;
    }
    public void FadeEnd()
    {
        _canvasGroup.interactable = true;
        EventSystem.current.sendNavigationEvents = true;
        if (_firstSelectedObj != null)
            EventSystem.current.SetSelectedGameObject(_firstSelectedObj);
    }
}
