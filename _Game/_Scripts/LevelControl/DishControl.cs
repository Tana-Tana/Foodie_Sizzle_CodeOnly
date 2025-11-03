using System.Collections;
using Sirenix.OdinInspector;
using UnityEngine;

public class DishControl : MonoBehaviour
{
    [SerializeField] private Dish dishPrefab;
    private Dish[] dishes = new Dish[10];
    private int lengthDishes = -1;
    public void OnInit()
    {
        for (int i = 0; i < lengthDishes; i++)
        {
            Vector3 position = GetDishPosition(i);
            dishes[i].OnInit(position, i);

            if (i != lengthDishes - 1) // neu khong phai dia tren cung thi khong hien data
            {
                dishes[i].OnDespawnSlot();
            }
        }
        
    }
    
    public void OnLoadData(DishData[] dishesData)
    {
        lengthDishes = dishesData.Length;
        for (int i = 0; i < lengthDishes; i++)
        {
            dishes[i] = Instantiate(dishPrefab, transform);
            dishes[i].OnLoadData(dishesData[i]);
        }
    }
    
    [Button]
    public void LoadSkewerFromDishToTray(Tray tray)
    {
        if (lengthDishes > 0 && tray.IsCanUse)
        {
            tray.SetDeActiveCollider();
            
            StartCoroutine(dishes[lengthDishes - 1].OnFillSkewerToTray(tray));
            lengthDishes -= 1;
            if (lengthDishes - 1 >= 0)
            {
                dishes[lengthDishes - 1].OnInitSlot();
            }
        }
    }
    
    private Vector3 GetDishPosition(int i)
    {
        return new Vector3(0, i * 0.1f, 0);
    }
}
