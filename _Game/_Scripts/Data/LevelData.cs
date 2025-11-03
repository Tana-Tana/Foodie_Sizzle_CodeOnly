using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

[System.Serializable]
public class LevelData
{
    [field: SerializeField] public LevelProposal Proposal { get; private set; }
    [field: SerializeField] public TrayData[] TrayData { get; private set; }
}

[System.Serializable]
public class TrayData
{
    [field: SerializeField] public Tray TrayPrefab { get; private set; }
    [field: SerializeField] public string ConditionOpenTray { get; private set; }
    [field: SerializeField] public DishData[] DishesData { get; private set; }
}

[System.Serializable]
public class DishData
{
    [field: SerializeField] public int Slot1 { get; private set; }
    [field: SerializeField] public int Slot2 { get; private set; }
    [field: SerializeField] public int Slot3 { get; private set; }
}