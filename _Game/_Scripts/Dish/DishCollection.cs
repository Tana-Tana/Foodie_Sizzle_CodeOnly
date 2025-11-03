using System.Collections;
using UnityEngine;

public class DishCollection : GameUnit
{
    [SerializeField] private SkewerFake[] skewers;
    [SerializeField] private AnimationCurve curve;
    
    public void OnInit(SkewerData skewerData)
    {
        for (int i=0; i<skewers.Length ;i++)
        {
            skewers[i].OnInit();
            skewers[i].SetSkewerData(skewerData);
        }
        
        // move
        UpdateUI();
        StartCoroutine(IEMove(LevelManager.Instance.PointReceiver,0.75f));
        Invoke(nameof(OnDespawn), 1.65f);
    }

    private void UpdateUI()
    {
        LevelManager.Instance.UpdateAmountCombo();
        UIManager.Instance.GetUI<CanvasGamePlay>().UpdateTextCombo(LevelManager.Instance.ComboAmount);
        LevelManager.Instance.UpdateAmountSkewer();
        UIManager.Instance.GetUI<CanvasGamePlay>().UpdateTextAmountSkewer(LevelManager.Instance.SkewerCollected);
    }
    
    private IEnumerator IEMove(Vector3 target, float duration)
    {
        yield return new WaitForSeconds(0.7f); // anim len dia
        float elapsed = 0;
        Vector3 startPos = transform.position;
        Vector3 direction = (target - startPos).normalized;

        Vector3 perpendicular = Vector3.Cross(direction, Vector3.forward).normalized * -1;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            Vector3 pos = Vector3.Lerp(startPos, target, t);

            float offset = curve.Evaluate(t);
            pos += perpendicular * offset;

            transform.position = pos;
            yield return null;
        }

        transform.position = target;
    }

    private void OnDespawn()
    {
        if (LevelManager.Instance.IsEndGame)
        {
            LevelManager.Instance.OnWin();
        }
        
        SimplePool.Despawn(this);
    }
}
