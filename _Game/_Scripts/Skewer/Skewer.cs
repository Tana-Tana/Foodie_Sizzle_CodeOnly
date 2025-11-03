using UnityEngine;

public class Skewer : MonoBehaviour
{
    [SerializeField] private SkewerData skewerData = null;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animatorHint = null;
    
    public virtual void OnInit()
    {
        gameObject.SetActive(true);
    }

    public virtual void OnDespawn()
    {
        gameObject.SetActive(false);
    }
    
    public virtual void SetSkewerData(SkewerData skewerData)
    {
        this.skewerData = skewerData;
        spriteRenderer.sprite = skewerData.Sprite;
    }

    public virtual void ChangeSortingLayer(string newLayer)
    {
        spriteRenderer.sortingLayerName = newLayer;
    }
    
    public void PlayAnimHint()
    {
        if (animatorHint != null)
        {
            animatorHint.enabled = true;
        }
    }
    
    public void StopAnimHint()
    {
        if (animatorHint != null)
        {
            animatorHint.enabled = false;
        }
    }
    
    protected void SetHide()
    {
        spriteRenderer.color = Color.clear;
    }
    
    #region Getters
    protected Material Material => spriteRenderer.material;
    public SkewerData SkewerData => skewerData;
    
    public SkewerType GetSkewerType => skewerData.Type;
    #endregion

    public void OnDespawnHint()
    {
        animatorHint.enabled = false;
    }

    public void OnInitHint()
    {
        animatorHint.enabled = true;
    }
}

