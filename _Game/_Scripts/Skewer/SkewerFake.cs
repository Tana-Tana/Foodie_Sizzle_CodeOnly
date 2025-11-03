using System.Collections;
using UnityEngine;

public class SkewerFake : Skewer
{
    [SerializeField] private SpriteRenderer spriteOutline;
    [SerializeField] private AnimationCurve fillCurve;
    private Coroutine moveCoroutine = null;
    private Coroutine scaleCoroutine = null;
    private Coroutine rotateCoroutine = null;
    private Coroutine fillCoroutine = null;
    
    public void OnSelect()
    {
        OnInit();
        transform.localPosition = Vector3.zero;
        spriteOutline.enabled = true;
        OnScale(Vector3.one * 1.25f, 0.25f);
        ChangeSortingLayer(SkewerConstant.SKEWER_SELECT);
    }
    
    public void OnDeselect(bool isSwap = false)
    {
        spriteOutline.enabled = false;
        ChangeSortingLayer(SkewerConstant.SKEWER_DEFAULT);
        OnScale(Vector3.one, 0.25f);
        if (isSwap) Invoke(nameof(OnDespawn), 0.25f);
    }

    public void OnDrag(Vector3 mousePos, Vector3 offset)
    {
        Vector3 localMousePos = transform.parent.InverseTransformPoint(mousePos);
        Vector3 localOffset = transform.parent.InverseTransformVector(offset);
        transform.localPosition = localMousePos + localOffset;
    }

    public void MoveToSlot(SlotFromTray slot)
    {
        OnDeselect();
        OnMove(slot, 0.25f);
    }

    public void OnFillToSlot(SlotFromTray slot)
    {
        OnFill(slot, 0.75f);
        OnScale(Vector3.one, 0.5f);
        OnRotate(Vector3.zero, 0.5f);
    }

    public void SetParentTransform(Transform parent)
    {
        transform.SetParent(parent);
    }
    
    public override void ChangeSortingLayer(string newLayer)
    {
        base.ChangeSortingLayer(newLayer);
        spriteOutline.sortingLayerName = newLayer;
    }
    
    public override void SetSkewerData(SkewerData skewerData)
    {
        base.SetSkewerData(skewerData);
        if (spriteOutline != null)
        {
            spriteOutline.sprite = skewerData.Sprite;
        }
    }

    private void OnMove(SlotFromTray slot, float duration)
    {
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
        }
        
        moveCoroutine = StartCoroutine(IEMoveCoroutineLocal(slot, duration));
    }
    
    private IEnumerator IEMoveCoroutineLocal(SlotFromTray slot, float duration)
    {
        SoundManager.Instance.PlayFx(FxID.DROP_SKEWER);

        Vector3 targetLocalPos = transform.parent.InverseTransformPoint(slot.transform.position);
        Vector3 startLocalPos = transform.localPosition;
        
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float easedT = Easing.EaseInOutQuad(t);
            
            transform.localPosition = Vector3.Lerp(startLocalPos, targetLocalPos, easedT);
            yield return null;
        }

        transform.localPosition = targetLocalPos;
        moveCoroutine = null;
        
        slot.OnInit(SkewerData);
        
        if (GameManager.Instance.IsGameState(GameState.GAMEPLAY))
        {
            LevelManager.Instance.TrayControl.CheckTrayIsFull(slot.Tray, slot.Skewer.SkewerData);
            LevelManager.Instance.TrayControl.CheckAndLoadDataFromDish();
        }
        
        OnDespawn();
    }
    
    private void OnScale(Vector3 targetScale, float duration)
    {
        if (scaleCoroutine != null)
        {
            StopCoroutine(scaleCoroutine);
        }
        
        scaleCoroutine = StartCoroutine(IEScaleCoroutine(targetScale, duration));
    }

    private IEnumerator IEScaleCoroutine(Vector3 targetScale, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Easing.EaseInOutQuad(t));
            
            yield return null;
        }
        
        transform.localScale = targetScale;
        scaleCoroutine = null;
    }

    private void OnRotate(Vector3 targetRotate, float duration)
    {
        if (rotateCoroutine != null)
        {
            StopCoroutine(rotateCoroutine);
        }

        rotateCoroutine = StartCoroutine(IERotateCoroutine(targetRotate, duration));
    }

    private IEnumerator IERotateCoroutine(Vector3 targetEuler, float duration)
    {
        Quaternion startRot = transform.localRotation; 
        Quaternion endRot = Quaternion.Euler(targetEuler);  
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float easedT = Easing.EaseInOutQuad(t);

            transform.localRotation = Quaternion.Slerp(startRot, endRot, easedT);

            yield return null;
        }

        transform.localRotation = endRot;
        rotateCoroutine = null;
    }

    private void OnFill(SlotFromTray slot, float duration)
    {
        if (fillCoroutine != null)
        {
            StopCoroutine(fillCoroutine);
        }
        
        fillCoroutine = StartCoroutine(IEFillCoroutine(slot, duration));
    }

    private IEnumerator IEFillCoroutine(SlotFromTray slot, float duration)
    {
        Vector3 startPos = transform.localPosition;
        Vector3 endPos = transform.parent.InverseTransformPoint(slot.transform.position);

        float elapsed = 0f;
        float jumpHeight = 2f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            float easeT = t * t * (3f - 2f * t);
            Vector3 pos = Vector3.Lerp(startPos, endPos, easeT);

            float height = fillCurve.Evaluate(easeT) * jumpHeight ;
            pos += (height * Vector3.up);

            transform.localPosition = pos;

            yield return null;
        }
        
        SetHide();
        transform.localPosition = endPos;
        fillCoroutine = null;
        
        slot.OnInit(SkewerData);
        slot.Tray.SetActiveCollider();
        OnDespawn();
    }
}
