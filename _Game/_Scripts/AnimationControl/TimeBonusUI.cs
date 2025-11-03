using Sirenix.OdinInspector;
using Spine.Unity;
using UnityEngine;

public class TimeBonusUI : MonoBehaviour
{
    [SerializeField] private SpineUIAnimationController controller;
    [SerializeField, SpineAnimation] private string anim;

    [Button]
    public void SetAnimation(bool loop = false)
    {
        gameObject.SetActive(true);
        controller.SetAnimation(anim, loop);
    }

    public void OnDespawn()
    {
        gameObject.SetActive(false);
    }
}
