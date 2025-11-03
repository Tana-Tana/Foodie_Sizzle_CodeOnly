using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CanvasLoading : UICanvas
{
    [SerializeField] private Image imageFill = null;
    [SerializeField] private TextMeshProUGUI text = null;

    [SerializeField] private RectTransform animLoading = null;
    public override void SetUp()
    {
        base.SetUp();
        imageFill.fillAmount = 0;
    }
    
    public override void Open()
    {
        base.Open();
        StartCoroutine(IECoroutine(4f));
    }
    
    private void Update()
    {
        AnimLoading();
    }

    private void AnimLoading()
    {
        RectTransform rt = imageFill.rectTransform;
        Vector2 size = rt.rect.size;
        float filledX = size.x * imageFill.fillAmount;
        animLoading.anchoredPosition = new Vector2(-size.x / 2f + filledX, animLoading.anchoredPosition.y);
    }

    private IEnumerator IECoroutine(float delay)
    {
        float time = 0;
        bool hasPaused = false;
        float pausePoint = 0.75f * delay; 

        while (time < delay)
        {
            time += Time.deltaTime;
            if (!hasPaused && time >= pausePoint)
            {
                hasPaused = true;
                yield return new WaitForSeconds(2.5f);
            }

            float easedT = Easing.EaseInOutQuad(time / delay);
            
            imageFill.fillAmount = Mathf.Lerp(imageFill.fillAmount, time/delay, easedT);
            
            text.text = (time/delay * 100f).ToString("F0") + "%";
            yield return null;
        }
        imageFill.fillAmount = 1;
        text.text = "100%";
        
        //todo: another ui canvas
        if (GameManager.Instance.IsGameState(GameState.MENU))
        {
            UIManager.Instance.CloseAll();
            UIManager.Instance.OpenUI<CanvasMenu>();
        }
        else if (GameManager.Instance.IsGameState(GameState.LOAD_GAMEPLAY))
        {
            UIManager.Instance.CloseAll();
            UIManager.Instance.OpenUI<CanvasGamePlay>();
            LevelManager.Instance.OnStart();
        }
    }
}
