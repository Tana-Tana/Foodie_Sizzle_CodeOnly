using UnityEngine;

public class Tray : MonoBehaviour
{
    [SerializeField] private SlotFromTray[] slots = new SlotFromTray[3];
    [SerializeField] private TrayType trayType = TrayType.BAKING;
    [SerializeField] private DishControl dishControl = null;
    [SerializeField] private BoxCollider2D boxCollider = null;
    
    private string conditionToUnlock = "";
    
    public virtual void OnInit(Vector3 position)
    {
        transform.localPosition = position;
        for (int i = 0; i< 3; ++i) slots[i].SetTray(this);
        dishControl.OnInit();
    }
    
    public void OnLoadData(DishData[] dishesData, string conditionToUnlock)
    {
        SetCondition(conditionToUnlock);
        dishControl.OnLoadData(dishesData);
        if (dishesData.Length == 0 && IsOpen) // mo rong ra thi dieu kien nay khong dung lam, tam thoi de nhu vay, sau co the la xet vao data trang thai bep nay co xuat hien tren scene khong
        {
            gameObject.SetActive(false);
        }
    }
    
    public void OnDespawn()
    {
        Destroy(gameObject);
    }

    public void SetActiveCollider()
    {
        boxCollider.enabled = true;
    }

    public void SetDeActiveCollider()
    {
        boxCollider.enabled = false;
    }
    
    public void SetEmptySlot()
    {
        for (int i = 0; i < 3; ++i)
        {
            slots[i].OnDespawn();
        }
    }
    
    public void OnPlayEffectSmoke()
    {
        for (int i = 0; i < 3; ++i)
        {
            if (slots[i].Skewer.gameObject.activeSelf)
            {
                SimplePool.Spawn<SmokeEffect>(PoolType.SMOKE, slots[i].transform.position + Vector3.up * 0.25f, Quaternion.identity).OnInit();
            }
        }
    }
    
    public bool IsFull
        => slots[0].Skewer.gameObject.activeSelf && slots[1].Skewer.gameObject.activeSelf && slots[2].Skewer.gameObject.activeSelf 
           && slots[0].Skewer.GetSkewerType == slots[1].Skewer.GetSkewerType && slots[1].Skewer.GetSkewerType == slots[2].Skewer.GetSkewerType;

    public bool IsEmpty => !slots[0].Skewer.gameObject.activeSelf && !slots[1].Skewer.gameObject.activeSelf &&
                           !slots[2].Skewer.gameObject.activeSelf;
    public bool IsOpen => conditionToUnlock == TrayConstant.TRAY_CONDITION_OPEN;
    
    public bool IsCanUse => IsOpen && !IsFull && boxCollider.enabled;
    protected void SetTrayType(TrayType trayType)
    {
        this.trayType = trayType;
    }

    protected void SetCondition(string condition)
    {
        this.conditionToUnlock = condition;
    }
    
    #region Getters
    public SlotFromTray[] Slots => slots;
    public Vector3 Position => transform.localPosition;
    public DishControl DishControl => dishControl;
    public string ConditionToUnlock => conditionToUnlock;
    #endregion
}

public enum TrayType
{
    BAKING = 0,
    SERVING = 1,
}