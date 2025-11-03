using UnityEngine;

public class SlotFromTray : Slot
{
    [SerializeField] private Skewer skewer;
    private Tray tray = null;
    
    public override void OnInit(SkewerData data)
    {
        base.OnInit(data);
        skewer.SetSkewerData(data);

        if (data.Type != SkewerType.NONE)
        {
            skewer.OnInit();
        }
        
        SkewerFake.OnDespawn();
    }

    public void SetTray(Tray tray)
    {
        this.tray = tray;
    }

    public override void OnDespawn()
    {
        base.OnDespawn();
        skewer.OnDespawn();
    }

    public void OnDespawnHint()
    {
        skewer.OnDespawnHint();
        SkewerFake.OnDespawnHint();
    }

    public void OnInitHint()
    {
        skewer.OnInitHint();
        SkewerFake.OnInitHint();
    }
    
    public bool IsEmpty() => skewer.gameObject.activeSelf == false;
    public Skewer Skewer => skewer;
    public Tray Tray => tray;

    
}
