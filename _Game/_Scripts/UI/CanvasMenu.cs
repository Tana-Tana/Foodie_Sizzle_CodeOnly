
using TMPro;
using UnityEngine;

public class CanvasMenu : UICanvas
{
    [SerializeField] private TextMeshProUGUI textLevel;
    
    public override void SetUp()
    {
        base.SetUp();
        textLevel.text = "Level " + LevelManager.Instance.LevelIndex; 
        
        SoundManager.Instance.ChangeSound(SoundID.BG_MENU, 0);
    }

    public void OpenSetting()
    {
        SoundManager.Instance.PlayFx(FxID.BUTTON);
        
        GameManager.Instance.ChangeState(GameState.PAUSE);
        UIManager.Instance.OpenUI<CanvasSetting>();
    }

    public void PlayGame()
    {
        SoundManager.Instance.PlayFx(FxID.BUTTON);
        
        GameManager.Instance.ChangeState(GameState.LOAD_GAMEPLAY);
        UIManager.Instance.CloseAll();
        UIManager.Instance.OpenUI<CanvasLoading>();
    }
}
