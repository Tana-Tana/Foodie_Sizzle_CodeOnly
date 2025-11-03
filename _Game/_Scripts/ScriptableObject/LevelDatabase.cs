using UnityEngine;

[CreateAssetMenu(fileName = "LevelDatabase", menuName = "ScriptableObject/LevelDatabase", order = 1)]
public class LevelDatabase : ScriptableObject
{
    [field: SerializeField] public LevelData[] LevelsData { get; private set; }
}
