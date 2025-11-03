using UnityEngine;

public class TrayNormal : Tray
{
    public override void OnInit(Vector3 position)
    {
        base.OnInit(position);
        SetTrayType(TrayType.BAKING);
        DishControl.LoadSkewerFromDishToTray(this);
    }
}
