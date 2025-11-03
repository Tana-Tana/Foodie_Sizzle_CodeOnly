using UnityEngine;

public class TimeControl : MonoBehaviour
{
    private float timeLevel = 0;
    
    public void OnInit(int timeLevel)
    {
        this.timeLevel = timeLevel;
    }

    public void AddTime(int timeBonus)
    {
        timeLevel += timeBonus;
        UIManager.Instance.GetUI<CanvasGamePlay>().UpdateTextTime(Mathf.CeilToInt(timeLevel));
    }
    
    private void Update()
    {
        if (timeLevel > 0 && GameManager.Instance.IsGameState(GameState.GAMEPLAY))
        {
            timeLevel -= Time.deltaTime;
            if (timeLevel <= 0)
            {
                timeLevel = 0;
                LevelManager.Instance.OnAddTime();
            }
            
            UIManager.Instance.GetUI<CanvasGamePlay>().UpdateTextTime(Mathf.CeilToInt(timeLevel));
        }
    }
}
