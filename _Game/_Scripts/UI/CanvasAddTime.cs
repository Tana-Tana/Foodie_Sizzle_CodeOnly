
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CanvasAddTime : UICanvas
{
    // anim
    [SerializeField] private Transform popup;
    [SerializeField] private float startScale = 0.6f;
    [SerializeField] private float endScale = 1f;
    [SerializeField] private float duration = 0.3f;
    
    //
    [SerializeField] private Image overlayUI;
    [SerializeField] private TimeBonusUI animTime;
    private const int timeBonus = 45;
    private Color prevColor = new Color(0,0,0,220f/255f);
    
    public override void Open()
    {
        base.Open();
        OnInit();
        StartCoroutine(ScalePopupCoroutine());
    }
    
    public void CLoseAddTime()
    {
        SoundManager.Instance.PlayFx(FxID.BUTTON);
        
        Close(0);
        UIManager.Instance.OpenUI<CanvasLose>();
    }

    public void AddTimeByAds()
    {
        SoundManager.Instance.PlayFx(FxID.BUTTON);
        
        overlayUI.color = new Color(1, 1, 1, 0);
        popup.gameObject.SetActive(false);
        animTime.SetAnimation();
        Invoke(nameof(AddTime), 5/3f);
    }

    public void AddTimeByCoins()
    {
        AddTimeByAds();
    }

    private void OnInit()
    {
        overlayUI.color = prevColor;
        popup.gameObject.SetActive(true);
    }
    
    private void AddTime()
    {
        animTime.OnDespawn();
        LevelManager.Instance.AddTime(timeBonus);
        
        GameManager.Instance.ChangeState(GameState.GAMEPLAY);
        Close(0);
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
