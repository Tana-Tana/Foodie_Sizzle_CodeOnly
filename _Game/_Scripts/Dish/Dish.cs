using System.Collections;
using UnityEngine;

public class Dish : MonoBehaviour
{
    [SerializeField] private SlotFromDish[] slots = new SlotFromDish[3];
    [SerializeField] private SpriteRenderer spriteRenderer;
    
    public void OnInit(Vector3 position, int bonusSortingOrder)
    {
        transform.localPosition = position;
        spriteRenderer.sortingOrder += bonusSortingOrder;
        OnShowSlot();
    }

    public void OnInitSlot()
    {
        Invoke(nameof(OnShowSlot), 1f);
    }
    
    public void OnDespawnSlot()
    {
        for (int i = 0; i < 3; ++i)
        {
            slots[i].OnDespawn();
        }
    }
    
    public void OnLoadData(DishData data)
    {
        slots[0].OnLoadData(data.Slot1);
        slots[1].OnLoadData(data.Slot2);
        slots[2].OnLoadData(data.Slot3);
    }

    public IEnumerator OnFillSkewerToTray(Tray tray)
    {
        spriteRenderer.sortingLayerName = DishConstant.DISH_FILL_LAYER;

        for (int i = 0; i < 3; ++i)
        {
            slots[i].SkewerFake.ChangeSortingLayer(DishConstant.DISH_FILL_LAYER);
            slots[i].SkewerFake.SetParentTransform(tray.Slots[i].transform);
        }

        yield return new WaitForSeconds(0.25f);
        for (int i =0 ;i < 3;++i)
        {
            slots[i].SkewerFake.OnFillToSlot(tray.Slots[i]);
            yield return new WaitForSeconds(0.05f);
        }
        
        yield return new WaitForSeconds(0.6f);
        OnHide();
        yield return new WaitForSeconds(0.4f);
        tray.OnPlayEffectSmoke();
    }

    private void OnHide()
    {
        StartCoroutine(IEHideCoroutine(Vector3.up/2, 1f));
        Invoke(nameof(OnDespawn), 1f);
    }

    private IEnumerator IEHideCoroutine(Vector3 position, float duration)
    {
        Vector3 targetPosition = transform.localPosition + position;
        float elapsed = 0;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, Easing.EaseInOutQuad(t));
            spriteRenderer.color = Color.Lerp(Color.white, Color.clear, t);
            yield return null;
        }
    }

    private void OnShowSlot()
    {
        for (int i = 0; i < 3; ++i)
        {
            slots[i].SkewerFake.OnInit();
        }
    }
    
    private void OnDespawn()
    {
        for (int i = 0; i < 3; ++i)
        {
            Destroy(slots[i].SkewerFake.gameObject);
        }
        Destroy(gameObject);
    }
}
