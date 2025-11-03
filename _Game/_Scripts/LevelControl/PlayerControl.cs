using System;
using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    [SerializeField] private float holdThreshold = 0.1f; // time to hold
    [SerializeField] private TrayControl trayControl;
    [SerializeField] private CameraControl cameraControl;
    
    // tap and hold condition
    private float pressTime = 0f;
    private bool isHolding = false;

    // detect object
    private Vector3 mousePos = Vector3.zero;
    private Vector3 offset = Vector3.zero;
    private Tray trayTmp = null;
    private Tray traySelection = null;
    private SlotFromTray slotSelection = null;
    private SlotFromTray slotHoldingEnd = null;
    private Skewer skewer = null;
    private SkewerFake skewerFake = null;

    // time not tap and hold
    private float timeRelax = 0;
    private float timeShowHint = 5f;
    private bool isShowHint = true;
    
    private void Start()
    {
        OnInit();
    }

    private void OnInit()
    {
        trayTmp = null;
        traySelection = null;
        slotSelection = null;
        slotHoldingEnd = null;
        skewer = null;
        skewerFake = null;
        isHolding = false;
        timeRelax = 0;
        isShowHint = true;
    }

    private void Update()
    {
        
        mousePos = cameraControl.MainCamera.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

        if (UIHelper.IsMouseOverUI()) return;
        if (Input.GetMouseButtonDown(0))
        {
            pressTime = 0;
            timeRelax = 0;
            isShowHint = false;
            trayControl.OnCloseHint();
        }
        
        if (Input.GetMouseButton(0))
        {
            pressTime += Time.deltaTime;

            if (!isHolding && pressTime >= holdThreshold)
            {
                isHolding = true;
                OnTap();
            }

            if (isHolding) 
            {
                OnHolding();
            }
        }
        
        if (Input.GetMouseButtonUp(0))
        {
            if (!isHolding && pressTime < holdThreshold)
            {
                OnTap();
            }
            else if (isHolding)
            {
                OnHoldEnd();
            }

            isShowHint = true;
            
        }
        
        // hint
        if (isShowHint && GameManager.Instance.IsGameState(GameState.GAMEPLAY))
        {
            timeRelax += Time.deltaTime;
            if (timeRelax >= timeShowHint)
            {
                trayControl.OnOpenHint();
            }
        }
    }
    
    private void OnTap()
    {
        GetTrayClosest();
        if (traySelection != null)
        {
            if (skewerFake == null) 
            {
                if (!GameManager.Instance.IsGameState(GameState.GAMEPLAY))
                {
                    GameManager.Instance.ChangeState(GameState.GAMEPLAY);
                }
                
                slotSelection = trayControl.GetSlotClosestByTap(traySelection, mousePos);
                if (slotSelection != null)
                {
                    if (!slotSelection.IsEmpty())
                    {
                        SoundManager.Instance.PlayFx(FxID.PICK_UP_SKEWER);
                        SetSkewerSelection();
                        OnSelect();
                        
                    }
                }
            }
            else
            {
                offset = skewerFake.transform.position - mousePos;
                slotSelection = trayControl.GetSlotClosestByTap(traySelection, mousePos, true);
                if (slotSelection != null)
                {
                    if (!slotSelection.IsEmpty())
                    {
                        SoundManager.Instance.PlayFx(FxID.PICK_UP_SKEWER);
                        SwapSkewers();
                    }
                    else
                    {
                        if (!isHolding || !slotSelection.SkewerFake.gameObject.activeSelf)
                        {
                            OnSkewerMove(slotSelection);
                        }
                    }
                }
            }
        }
    }

    private void OnHolding()
    {
        if (skewerFake != null)
        {
            mousePos.z = 0;
            offset.z = 0;
            skewerFake.OnDrag(mousePos, offset);
        }
    }

    private void OnHoldEnd()
    {
        if (skewerFake != null)
        {
            GetTrayClosest();

            if (traySelection != null)
            {
                slotHoldingEnd = trayControl.GetSlotClosestByHold(traySelection, skewerFake.transform.position); // empty slot only and distance check
                if (slotHoldingEnd != null)
                {
                    OnSkewerMove(slotHoldingEnd);
                    return;
                }
            }
            OnSkewerMove(slotSelection);
        }

        isHolding = false;
    }

    private void GetTrayClosest()
    {
        RaycastHit2D[] hits = Physics2D.RaycastAll(mousePos, Vector2.zero);
        float distanceMax = float.MaxValue;
        trayTmp = null;
        
        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider == null) continue;
            trayTmp = trayControl.GetTray(hit.collider.gameObject);
            if (trayTmp != null && trayTmp.IsCanUse)
            {
                float distance = Vector2.Distance(trayTmp.transform.position, mousePos);
                if (distance < distanceMax)
                {
                    distanceMax = distance;
                    traySelection = trayTmp;
                }
            }
        }
    }
    
    private void SwapSkewers()
    {
        OnDeselect();
        SetSkewerSelection();
        OnSelect();
    }

    private void OnDeselect()
    {
        skewerFake.OnDeselect(true);
        skewer.OnInit();
    }
    
    private void SetSkewerSelection()
    {
        skewerFake = slotSelection.SkewerFake;
        skewer = slotSelection.Skewer;
    }

    private void OnSelect()
    {
        skewerFake.OnSelect();
        skewer.OnDespawn();
        offset = skewerFake.transform.position - mousePos;
        offset.z = 0;
    }

    private void OnSkewerMove(SlotFromTray slot)
    {
        skewerFake.MoveToSlot(slot);
        OnInit();
    }
}