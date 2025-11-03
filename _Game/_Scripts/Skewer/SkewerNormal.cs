using System.Collections;
using UnityEngine;

public class SkewerNormal : Skewer
{
    private Coroutine coroutine = null;
    
    public override void OnInit()
    {
        base.OnInit();

        if (coroutine != null)
        {
            StopCoroutine(coroutine);
        }
        
        // default, chua phan biet giua 2 loai trayBaking, trayServing
        coroutine = StartCoroutine(IEAlphaMaterial(1, 1f));
    }
    
    private IEnumerator IEAlphaMaterial(float targetAlpha, float duration)
    {
        if (Material == null)
            yield break;

        Color outlineColor = Material.GetColor(SkewerConstant.OUTLINE_COLOR);
        float startAlpha = 0f;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = Mathf.Clamp01(time / duration);

            float newAlpha = Mathf.Lerp(startAlpha, targetAlpha, t);
            outlineColor.a = newAlpha;
            Material.SetColor(SkewerConstant.OUTLINE_COLOR, outlineColor);

            yield return null;
        }

        outlineColor.a = targetAlpha;
        Material.SetColor(SkewerConstant.OUTLINE_COLOR, outlineColor);
    }
}
