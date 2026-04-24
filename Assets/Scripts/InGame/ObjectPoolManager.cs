using UnityEngine;
using UnityEngine.Pool;

public class ObjectPoolManager : SingletonBehaviour<ObjectPoolManager>
{
    public IObjectPool<SkillButton> SkillButtonPool { get; private set; }
    public readonly int SKILL_BTN_Max_SIZE = 8;
    public readonly int SKILL_BTN_MIN_SIZE = 1;

    [Header("Prefabs")]
    [SerializeField] private GameObject SkillBtnPrefab;

    protected override void Init()
    {
        IsDestroyOnLoad = true;
        base.Init();

        CreatePools();  

    }

    private void CreatePools()
    {
        SkillButton skillButtonObj = SkillBtnPrefab.GetComponent<SkillButton>();
        var pool = new ObjectPool<SkillButton>(
            createFunc: () => Instantiate(skillButtonObj),
            actionOnGet: ActivateBtn,
            actionOnRelease: DisableBtn,
            collectionCheck: false,
            defaultCapacity: SKILL_BTN_Max_SIZE,
            maxSize: SKILL_BTN_MIN_SIZE);
        SkillButtonPool = pool;
    }

    private void ActivateBtn(SkillButton obj)
    {
        obj.gameObject.SetActive(true);
    }

    private void DisableBtn(SkillButton obj)
    {
        obj.gameObject.SetActive(false);
    }

    public SkillButton CreateSkillBtn(Transform spawnParent)
    {
        if (SkillButtonPool == null)
        {
            Debug.Log("Skill Button Pools is nothing.");
            return null;
        }

        var SkillButton = SkillButtonPool.Get();
        if (spawnParent != null)
            SkillButton.transform.SetParent(spawnParent, false);

        return SkillButton;
    }

    public void RemoveSkillBtn(SkillButton obj)
    {
        SkillButtonPool.Release(obj);
    }
}
