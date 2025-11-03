using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanvasWin : UICanvas
{
    public override void SetUp()
    {
        base.SetUp();
        SoundManager.Instance.PlayFx(FxID.BG_WIN);
    }

    public override void Open()
    {
        base.Open();
        LevelManager.Instance.SetNextLevelIndex();
        DataManager.Instance.SetLevelData(LevelManager.Instance.LevelIndex);
    }

    public void OnCollectReward()
    {
        BackToMenu();
    }
    
    public void OnCollectDuplicateReward()
    {
        BackToMenu();
    }
    
    private void BackToMenu()
    {
        GameManager.Instance.ChangeState(GameState.MENU);
        UIManager.Instance.CloseAll();
        UIManager.Instance.OpenUI<CanvasLoading>();
    }
}
