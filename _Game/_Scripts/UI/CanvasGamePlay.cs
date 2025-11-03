using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CanvasGamePlay : UICanvas
{
    [SerializeField] private TextMeshProUGUI textLevel;
    [SerializeField] private TextMeshProUGUI textSkewerAmount;
    [SerializeField] private TextMeshProUGUI textTime;

    [SerializeField] private Image imageFillCombo;
    [SerializeField] private TextMeshProUGUI textCombo;
    private Coroutine coroutineCombo;
    
    public override void SetUp()
    {
        base.SetUp();
        textLevel.text = "Level " + DataManager.Instance.LevelName;
        UpdateTextAmountSkewer(0);
        UpdateTextTime(DataManager.Instance.LevelTime);
        
        SoundManager.Instance.ChangeSound(SoundID.BG_GAMEPLAY, 0);
    }

    public void OpenSetting()
    {
        SoundManager.Instance.PlayFx(FxID.BUTTON);
        
        GameManager.Instance.ChangeState(GameState.PAUSE);
        UIManager.Instance.OpenUI<CanvasSetting>();
    }
    
    public void UpdateTextTime(int time)
    {
        int minutes = time / 60;
        int seconds = time % 60;

        textTime.text = $"{minutes:D2} : {seconds:D2}";
    }

    public void UpdateTextAmountSkewer(int skewer)
    {
        textSkewerAmount.text =  skewer + "/" + DataManager.Instance.LevelAmountSkewer;
    }

    public void UpdateTextCombo(int combo)
    {
        if (coroutineCombo != null)
        {
            StopCoroutine(coroutineCombo);
        }

        PlayFxCombo(combo);
        imageFillCombo.fillAmount = 1;
        textCombo.gameObject.SetActive(false);
        textCombo.text = "Combo x" + combo;
        textCombo.gameObject.SetActive(true);

        coroutineCombo = StartCoroutine(IEComboFill( Mathf.Max(1f, 20 - combo)));
    }

    private void PlayFxCombo(int combo)
    {
        if (combo == 1) SoundManager.Instance.PlayFx(FxID.FINISH_COMBO_1);
        else if (combo == 2) SoundManager.Instance.PlayFx(FxID.FINISH_COMBO_2);
        else if (combo == 3) SoundManager.Instance.PlayFx(FxID.FINISH_COMBO_3);
        else if (combo >= 4) SoundManager.Instance.PlayFx(FxID.FINISH_COMBO_4);
    }

    private IEnumerator IEComboFill(float delay)
    {
        float time = delay;
        float startFill = imageFillCombo.fillAmount;
        
        while (time > 0)
        {
            time -= Time.deltaTime;
            float t = 1 - (time / delay);
            float easedT = Easing.EaseInOutQuad(t); 
            imageFillCombo.fillAmount = Mathf.Lerp(startFill, 0, easedT);
            yield return null;
        }
        
        LevelManager.Instance.ResetCombo();
        imageFillCombo.fillAmount = 0;
        textCombo.gameObject.SetActive(false);
    }
}
