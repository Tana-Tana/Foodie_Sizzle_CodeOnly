using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrayLockBySkewer : Tray
{
   
    [SerializeField] private SpriteRenderer conditionSprite = null;
    [SerializeField] private Animator conditionAnimator = null;
    private SkewerData skewerUnlockData = null;
    
    public override void OnInit(Vector3 position)
    {
        base.OnInit(position);
        SetTrayType(TrayType.BAKING);
        OnConvertCondition(ConditionToUnlock);
        conditionSprite.sprite = skewerUnlockData.Sprite;
    }

    public void OnUnlockTray()
    {
        SetCondition(TrayConstant.TRAY_CONDITION_OPEN);
        conditionAnimator.enabled = true;
        StartCoroutine(IELoadSkewer(0.5f));
    }
    
    private IEnumerator IELoadSkewer(float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(conditionAnimator.gameObject);
        SetActiveCollider();
        DishControl.LoadSkewerFromDishToTray(this);
    }
    
    private void OnConvertCondition(string condition)
    {
        int id = int.Parse(condition);
        skewerUnlockData = DataManager.Instance.GetSkewerData(id);
    }

    #region Getters

    public SkewerData SkewerUnlockData => skewerUnlockData;

    #endregion
}
