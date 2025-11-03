using UnityEngine;

public enum GameState
{
    MENU = 0,
    LOAD_GAMEPLAY = 1,
    WIN = 2,
    LOSE = 3,
    GAMEPLAY = 4,
    PAUSE = 5,
}

public class GameManager : Singleton<GameManager>
{
    private GameState gameState = GameState.MENU;
    private GameState previousState = GameState.MENU;
    
    private void Awake()
    {
        Input.multiTouchEnabled = false; // tranh nhieu diem cham
        Application.targetFrameRate = 60; // dat framerate
        Screen.sleepTimeout = SleepTimeout.NeverSleep; // khong cho ngu may
        
        //xu li tai tho
        int maxScreenHeight = 1280;
        float ratio = (float)Screen.currentResolution.width / (float)Screen.currentResolution.height;
        if (Screen.currentResolution.height > maxScreenHeight)
        {
            Screen.SetResolution(Mathf.RoundToInt(ratio * (float)maxScreenHeight), maxScreenHeight, true);
        }
    }
    private void Start()
    {
        OnInit();
    }

    private void OnInit()
    {
        DataManager.Instance.OnInit();
        SoundManager.Instance.OnInit();
        ChangeState(GameState.MENU);
        UIManager.Instance.OpenUI<CanvasLoading>();
    }

    public bool IsGameState(GameState state) => gameState == state;
    public bool IsPreviousGameState(GameState state) => previousState == state;    
    
    public void ChangeState(GameState state)
    {
        previousState = gameState;
        gameState = state;
    }

    public void ChangePreviousState()
    {
        gameState = previousState;
    }
}
