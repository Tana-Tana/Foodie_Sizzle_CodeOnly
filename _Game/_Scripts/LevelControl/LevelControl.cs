using System;
using UnityEngine;

public class LevelControl : MonoBehaviour
{
    [SerializeField] private TrayControl trayControl;
    [SerializeField] private CameraControl cameraControl;
    [SerializeField] private TimeControl timeControl;
    [SerializeField] private Transform pointReceiver;

    private int skewerAmount = 0;
    private int comboAmount = 0;
    
    public void OnInit()
    {
        trayControl.OnInit(DataManager.Instance.LevelRows, DataManager.Instance.LevelCols);
        cameraControl.FitCameraToLevel(trayControl.BottomLeft, trayControl.TopRight);
    }
    
    public void OnLoadLevel()
    {
        skewerAmount = 0;
        comboAmount = 0;
        trayControl.OnLoadData(DataManager.Instance.LevelData);
        timeControl.OnInit(DataManager.Instance.LevelTime);
    }
    
    public void OnDespawn()
    {
        if (DataManager.Instance.LevelData != null)
        {
            trayControl.OnDespawn(DataManager.Instance.LevelRows, DataManager.Instance.LevelCols);
        }
    }
    
    public void UpdateAmountSkewer()
    {
        skewerAmount++;
    }

    public void UpdateAmountCombo()
    {
        comboAmount++;
    }

    public void ResetCombo()
    {
        comboAmount = 0;
    }
    
    public bool IsEndGame => skewerAmount == DataManager.Instance.LevelAmountSkewer;
    #region Getters

    public TimeControl TimeControl => timeControl;
    public TrayControl TrayControl => trayControl;
    public Vector3 PointReceiver => pointReceiver.position;
    public int SkewerAmount => skewerAmount;
    public int ComboAmount => comboAmount;
    
    #endregion
}
