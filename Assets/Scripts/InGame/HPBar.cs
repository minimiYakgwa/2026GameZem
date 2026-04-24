using UnityEngine;

public class HPBar : MonoBehaviour
{
    [SerializeField] private GameObject[] _hpImages;

    public void UpdateHpBar(int index)
    {
        for(int i = _hpImages.Length-1; i >= index; i--)
        {
            if (_hpImages[i] == null || !_hpImages[i].activeSelf) continue;
            _hpImages[i].SetActive(false);
        }
        
    }
}
