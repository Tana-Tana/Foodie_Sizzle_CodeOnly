using System.Collections;
using UnityEngine;

public class CanvasSetting : UICanvas
{
    [SerializeField] private GameObject gamePlayListButton;
    [SerializeField] private GameObject menuListButton;
    
    [SerializeField] private GameObject soundOn;
    [SerializeField] private GameObject fxOn;
    [SerializeField] private GameObject vibrationOn;
    
    [SerializeField] private GameObject soundOff;
    [SerializeField] private GameObject fxOff;
    [SerializeField] private GameObject vibrationOff;
    
    // anim
    [SerializeField] private Transform popup;
    [SerializeField] private float startScale = 0.6f;
    [SerializeField] private float endScale = 1f;
    [SerializeField] private float duration = 0.3f;
    public override void SetUp()
    {
        base.SetUp();
        if (GameManager.Instance.IsPreviousGameState(GameState.MENU))
        {
            gamePlayListButton.SetActive(false);
            menuListButton.SetActive(true);
        }
        else if (GameManager.Instance.IsPreviousGameState(GameState.LOAD_GAMEPLAY)
                 || GameManager.Instance.IsPreviousGameState(GameState.GAMEPLAY))
        {
            menuListButton.SetActive(false);
            gamePlayListButton.SetActive(true);
        }
    }

    public override void Open()
    {
        base.Open();
        StartCoroutine(ScalePopupCoroutine());
    }

    public void CloseSetting()
    {
        SoundManager.Instance.PlayFx(FxID.BUTTON);
        
        GameManager.Instance.ChangePreviousState();
        Close(0);
    }

    public void OnSound()
    {
        SoundManager.Instance.PlayFx(FxID.BUTTON);
        
        if (soundOn.activeSelf)
        {
            SoundManager.Instance.SetSoundStatus(0);
            soundOn.SetActive(false);
            soundOff.SetActive(true);
        }
        else
        {
            SoundManager.Instance.SetSoundStatus(1);
            soundOn.SetActive(true);
            soundOff.SetActive(false);
        }
    }

    public void OnFx()
    {
        SoundManager.Instance.PlayFx(FxID.BUTTON);
        
        if (fxOn.activeSelf)
        {
            SoundManager.Instance.SetFxStatus(0);
            fxOn.SetActive(false);
            fxOff.SetActive(true);
        }
        else
        {
            SoundManager.Instance.SetFxStatus(1);
            fxOn.SetActive(true);
            fxOff.SetActive(false);
        }
    }

    public void OnVibration()
    {
        SoundManager.Instance.PlayFx(FxID.BUTTON);
        
        if (vibrationOn.activeSelf)
        {
            vibrationOn.SetActive(false);
            vibrationOff.SetActive(true);
        }
        else
        {
            vibrationOn.SetActive(true);
            vibrationOff.SetActive(false);
        }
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

    public void OnContinue()
    {
        SoundManager.Instance.PlayFx(FxID.BUTTON);
        
        CloseSetting();
    }

    public void OnOpenCre()
    {
        SoundManager.Instance.PlayFx(FxID.BUTTON);
        
        string url = "https://github.com/Tana-Tana/Foodie_Sizzle";
        Application.OpenURL(url);
    }
    
    private IEnumerator ScalePopupCoroutine()
    {
        popup.localScale = Vector3.one * startScale;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            float easedT = Easing.EaseOutBack(t);

            float scale = Mathf.Lerp(startScale, endScale, easedT);
            popup.localScale = new Vector3(scale, scale, 1);

            yield return null;
        }

        popup.localScale = Vector3.one * endScale;
    }
    
}
