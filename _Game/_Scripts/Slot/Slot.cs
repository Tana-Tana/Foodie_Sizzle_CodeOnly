using UnityEngine;

public class Slot : MonoBehaviour
{
    [SerializeField] private SkewerFake skewerFake;

    public virtual void OnInit(SkewerData data)
    {
        skewerFake.SetSkewerData(data);
    }

    public virtual void OnDespawn()
    {
        SkewerFake.OnDespawn();
    }
    
    public void OnLoadData(int id)
    {
        SkewerData data = DataManager.Instance.GetSkewerData(id);
        if (data == null)
        {
            Debug.LogError("Error skewerDatabase");
            return;
        }
        
        skewerFake.SetSkewerData(data);
    }
    
    #region Getters
    public SkewerFake SkewerFake => skewerFake;
    #endregion
}
