using System.Collections;
using UnityEngine;

public class TrayAds : Tray
{
    [SerializeField] private Animator animator;
    public override void OnInit(Vector3 position)
    {
        base.OnInit(position);
        SetTrayType(TrayType.BAKING);
    }

    public void OnUnLockTray()
    {
        SetCondition(TrayConstant.TRAY_CONDITION_OPEN);
        animator.enabled = true;
        StartCoroutine(IELoadSkewer(0.5f));
    }
    
    private IEnumerator IELoadSkewer(float delay)
    {
        SetActiveCollider();
        yield return new WaitForSeconds(delay);
        Destroy(animator.gameObject);
    }
}
