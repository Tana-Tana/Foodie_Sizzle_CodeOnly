
public class CanvasLose : UICanvas
{
    public override void SetUp()
    {
        base.SetUp();
        SoundManager.Instance.PlayFx(FxID.BG_LOSE);
    }

    public void OnRetry()
    {
        SoundManager.Instance.PlayFx(FxID.BUTTON);
        
        GameManager.Instance.ChangeState(GameState.LOAD_GAMEPLAY);
        UIManager.Instance.CloseAll();
        UIManager.Instance.OpenUI<CanvasLoading>();
    }

    public void BackToMenu()
    {
        SoundManager.Instance.PlayFx(FxID.BUTTON);
        
        GameManager.Instance.ChangeState(GameState.MENU);
        UIManager.Instance.CloseAll();
        UIManager.Instance.OpenUI<CanvasLoading>();
    }
}
