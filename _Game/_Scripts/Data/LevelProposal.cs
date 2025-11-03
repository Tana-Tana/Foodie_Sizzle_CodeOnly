using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LevelProposal
{
    [field: SerializeField] public int LevelIndex { get; private set; } = 0;
    [field: SerializeField] public int Time { get; private set; } = 300;
    [field: SerializeField] public int Skewers { get; private set; } = 0;
    [field: SerializeField] public int Rows { get; private set; } = 5;
    [field: SerializeField] public int Cols { get; private set; } = 5;
}
