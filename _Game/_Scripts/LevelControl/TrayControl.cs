using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class TrayControl : MonoBehaviour
{
    private Tray[] trays = new Tray[15];
    private int lengthTray = -1;
    private Vector3 bottomLeft = Vector3.zero;
    private Vector3 topRight = Vector3.zero;
    
    // hint
    private SlotFromTray slot1 = null;
    private SlotFromTray slot2 = null;
    private SlotFromTray slot3 = null;

    public void OnInit(int rows, int cols)
    {
        int elementIndex = 0;
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; ++j)
            {
                Vector3 position = GetTrayPosition(i, j);
                trays[elementIndex++].OnInit(position);
            }
        }
        
        RandomTrayPosition();
    }

    public void OnLoadData(LevelData levelData)
    {
        lengthTray = levelData.Proposal.Rows * levelData.Proposal.Cols;
        for (int i = 0; i < lengthTray; i++)
        {
            trays[i] = Instantiate(levelData.TrayData[i].TrayPrefab, transform);
            trays[i].OnLoadData(levelData.TrayData[i].DishesData, levelData.TrayData[i].ConditionOpenTray);
        }
    }

    public void OnDespawn(int rows, int cols)
    {
        for (int i = 0; i < lengthTray; ++i)
        {
            trays[i].OnDespawn();
        }
    }

    public Tray GetTray(GameObject trayGameObject)
    {
        foreach (Tray tray in trays)
        {
            if (tray.gameObject == trayGameObject)
            {
                return tray;
            }
        }

        return null;
    }
    
    public SlotFromTray GetSlotClosestByTap(Tray traySelection, Vector3 mousePos, bool isMove = false)
    {
        SlotFromTray slotClosest = null;
        float distanceClosest = float.MaxValue;

        foreach (SlotFromTray slot in traySelection.Slots)
        {
            if (OnDistanceByTap(mousePos, slot.transform.position, isMove))
            {
                float distance = Vector3.Distance(mousePos, slot.transform.position);
                if (distance < distanceClosest)
                {
                    slotClosest = slot;
                    distanceClosest = distance;
                }
            }
        }

        return slotClosest;
    }
    
    public SlotFromTray GetSlotClosestByHold(Tray traySelection, Vector3 centerPos)
    {
        SlotFromTray slotClosest = null;
        float distanceClosest = float.MaxValue;

        foreach (SlotFromTray slot in traySelection.Slots)
        {
            if (slot.IsEmpty() && OnDistanceByHold(centerPos, slot.transform.position))
            {
                float distance = Vector3.Distance(centerPos, slot.transform.position);
                if (distance < distanceClosest)
                {
                    slotClosest = slot;
                    distanceClosest = distance;
                }
            }
        }

        return slotClosest;
    }

    public void CheckTrayIsFull(Tray tray, SkewerData skewerData)
    {
        if (tray.IsFull)
        {
            tray.SetEmptySlot();
            SimplePool.Spawn<DishCollection>(PoolType.DISH_COLLECTION, tray.transform.localPosition,
                Quaternion.identity).OnInit(skewerData);
            CheckOpenTrayLockBySkewer(skewerData.Type);
        }
    }

    public void CheckAndLoadDataFromDish()
    {
        for (int i = 0; i < lengthTray; ++i)
        {
            if (trays[i] != null && trays[i].IsCanUse && trays[i].IsEmpty)
            {
                trays[i].DishControl.LoadSkewerFromDishToTray(trays[i]);
            }
        }
    }

    public void OnOpenHint()
    {
        FindHint();
        
        if (slot1 != null && slot2 != null && slot3 != null)
        {
            slot1.OnInitHint();
            slot2.OnInitHint();
            slot3.OnInitHint();
        }
    }

    public void OnCloseHint()
    {
        if (slot1 != null && slot2 != null && slot3 != null)
        {
            slot1.OnDespawnHint();
            slot2.OnDespawnHint();
            slot3.OnDespawnHint();
            
            slot1 = null;
            slot2 = null;
            slot3 = null;
        }
    }
    
    private void FindHint()
    {
        Dictionary<int, int> typeCount = new Dictionary<int, int>();
        for (int i = 0; i < lengthTray; ++i)
        {
            if (trays[i].IsCanUse)
            {
                for (int j = 0; j < 3; ++j)
                {
                    if (!trays[i].Slots[j].IsEmpty())
                    {
                        int type = (int)trays[i].Slots[j].Skewer.GetSkewerType;
                        if (typeCount.ContainsKey(type))
                        {
                            typeCount[type]++;
                            if (typeCount[type] == 3) // neu co 3 loai giong nhau thi luu lai de hien hint
                            {
                                // tim lai 3 slot do de hien hint
                                for (int m = 0; m < lengthTray; ++m)
                                {
                                    if (trays[m].IsCanUse)
                                    {
                                        for (int n = 0; n < 3; ++n)
                                        {
                                            if (!trays[m].Slots[n].IsEmpty() && (int)trays[m].Slots[n].Skewer.GetSkewerType == type)
                                            {
                                                if (slot1 == null)
                                                {
                                                    slot1 = trays[m].Slots[n];
                                                }
                                                else if (slot2 == null)
                                                {
                                                    slot2 = trays[m].Slots[n];
                                                }
                                                else if (slot3 == null)
                                                {
                                                    slot3 = trays[m].Slots[n];
                                                    return; // da tim duoc 3 slot de hien hint thi thoat luon
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            typeCount[type] = 1;
                        }
                    }
                }
            }
        }
    }
    
    private void RandomTrayPosition()
    {
        // luu lai vi tri cho viec xet camera
        bottomLeft = trays[0].Position;
        topRight = trays[lengthTray - 1].Position;
        
        // doi cho vi tri tray
        for (int i = 0; i < lengthTray; i++)
        {
            int randomIndex = Random.Range(0, lengthTray);
            (trays[i].transform.localPosition, trays[randomIndex].transform.localPosition) = (trays[randomIndex].transform.localPosition, trays[i].transform.localPosition);
        }
    }
    
    private void CheckOpenTrayLockBySkewer(SkewerType type)
    {
        for (int i = 0; i < lengthTray; i++)
        {
            if (trays[i] as TrayLockBySkewer)
            {
                if (((TrayLockBySkewer)trays[i]).SkewerUnlockData.Type == type && !trays[i].IsOpen)
                {
                    ((TrayLockBySkewer)trays[i]).OnUnlockTray();
                }
            }
        }
    }
    
    #region Getters

    public Vector3 BottomLeft => bottomLeft;
    public Vector3 TopRight => topRight;

    #endregion

    private Vector3 GetTrayPosition(int row, int col)
    {
        return new Vector3(col * 4f, row * 4f, 0);
    }

    private bool OnDistanceByTap(Vector3 tapPos, Vector3 slotPos, bool isMove)
    {
        bool checkX = Mathf.Abs(tapPos.x - slotPos.x) <= (isMove ? 4f : 1.5f);
        bool checkY = Mathf.Abs(slotPos.y - tapPos.y) <= (isMove ? 4f : 1.5f);
        return checkX && checkY;
    }

    private bool OnDistanceByHold(Vector3 centerPos, Vector3 transformPosition)
    {
        bool checkX = Mathf.Abs(centerPos.x - transformPosition.x) <= 5f;
        bool checkY = Mathf.Abs(transformPosition.y - centerPos.y) <= 5f;
        return checkX && checkY;
    }
    
}