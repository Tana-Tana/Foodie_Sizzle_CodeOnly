using Sirenix.OdinInspector;
using UnityEngine;

public class LevelManager : Singleton<LevelManager>
{
    [SerializeField] private LevelControl levelControl;
    private int levelIndex = 0;
    
    [Button]
    public void OnStart()
    {
        GameManager.Instance.ChangeState(GameState.LOAD_GAMEPLAY);
        
        OnDespawn();
        OnLoadLevel(levelIndex);
        OnInit();
    }
    
    private void OnInit()
    {
        levelControl.OnInit();
    }

    private void OnDespawn()
    {
        levelControl.OnDespawn();
    }

    private void OnLoadLevel(int levelIndex)
    {
        DataManager.Instance.SetLevelData(levelIndex);
        
        this.levelIndex = levelIndex;
        levelControl.OnLoadLevel();
    }
    
    [Button]
    public void OnPlayLevel(int index)
    {
        OnDespawn();
        OnLoadLevel(index);
        OnInit();
    }
    
    [Button]
    public void OnWin()
    {
        GameManager.Instance.ChangeState(GameState.WIN);
        UIManager.Instance.OpenUI<CanvasWin>();
    }

    [Button]
    public void OnLose()
    {
        GameManager.Instance.ChangeState(GameState.LOSE);
        UIManager.Instance.OpenUI<CanvasLose>();
    }

    [Button]
    public void OnAddTime()
    {
        GameManager.Instance.ChangeState(GameState.PAUSE);
        UIManager.Instance.OpenUI<CanvasAddTime>();
    }
    
    public void SetLevelIndex(int levelIndex)
    {
        this.levelIndex = levelIndex;
    }
    
    public void SetNextLevelIndex()
    {
        levelIndex++;
        if (levelIndex > 5)
        {
            levelIndex = 5;
        }
    }

    public void AddTime(int timeBonus) => levelControl.TimeControl.AddTime(timeBonus);
    public void UpdateAmountSkewer() => levelControl.UpdateAmountSkewer();
    
    public void UpdateAmountCombo() => levelControl.UpdateAmountCombo();
    public void ResetCombo() => levelControl.ResetCombo();
    
    public bool IsEndGame => levelControl.IsEndGame;
    
    #region Getters
    
    public int LevelIndex => levelIndex;
    public TrayControl TrayControl => levelControl.TrayControl;
    
    public int SkewerCollected => levelControl.SkewerAmount;
    
    public int ComboAmount => levelControl.ComboAmount;
    public Vector3 PointReceiver => levelControl.PointReceiver;
    #endregion
}
