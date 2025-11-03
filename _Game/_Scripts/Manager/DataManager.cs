using UnityEngine;

public class DataManager : Singleton<DataManager>
{
    [SerializeField] private SkewerDatabase skewerDatabase;
    [SerializeField] private LevelDatabase levelDatabase;
    private LevelData levelData = null;
    private int randomSkewerData = 0;
    
    public void OnInit()
    {
        LevelManager.Instance.SetLevelIndex(DataPrefs.GetLevelCurrent());
        SetLevelData(DataPrefs.GetLevelCurrent());
    }
    
    public void SetLevelData(int levelIndex)
    {
        levelData = levelDatabase.LevelsData[levelIndex-1];
        DataPrefs.SetLevelCurrent(levelIndex);
        randomSkewerData = (int) Random.Range(71, 200);
    }

    public SkewerData GetSkewerData(int id) // tam thoi de anh xa dung data
    {
        int idSkewer = id != -1 ? (id + randomSkewerData) % 71 : -1; // 71 la so skewer
        
        foreach (SkewerData data in skewerDatabase.SkewersData)
        {
            SkewerType type = data.Type;
            if (idSkewer == (int)type)
            {
                return data;
            }
        }

        return null;
    }
    
    #region Getters
    public LevelData LevelData => levelData;
    public int LevelCols => LevelData.Proposal.Cols;
    public int LevelRows => LevelData.Proposal.Rows;
    public int LevelTime => LevelData.Proposal.Time;
    public int LevelAmountSkewer => LevelData.Proposal.Skewers;
    public int LevelName => LevelData.Proposal.LevelIndex;

    #endregion
}

public static class DataPrefs
{
    private const int LEVEL_CURRENT_DEFAULT = 1;
    
    public static int GetLevelCurrent()
    {
        return PlayerPrefs.GetInt(DataConstant.LEVEL_CURRENT_KEY, LEVEL_CURRENT_DEFAULT);
    }
    
    public static void SetLevelCurrent(int levelIndex)
    {
        PlayerPrefs.SetInt(DataConstant.LEVEL_CURRENT_KEY, levelIndex);
    }
}

public static class DataConstant
{
    public const string LEVEL_CURRENT_KEY = "LEVEL_CURRENT";
}
