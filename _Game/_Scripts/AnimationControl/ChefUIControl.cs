using Sirenix.OdinInspector;
using Spine.Unity;
using UnityEngine;

public class ChefUIControl : MonoBehaviour
{
    [SerializeField] private SpineUIAnimationController controller;
    [SerializeField, SpineAnimation] private string winAnimation;
    [SerializeField, SpineAnimation] private string loseAnimation;
    [SerializeField, SpineAnimation] private string idleAnimation;

    [Button]
    public void SetAnimation(string name, bool loop = true)
    {
        controller.SetAnimation(name, loop);
    }

    #region Getters

    public string WinAnimation => winAnimation;
    public string LoseAnimation => loseAnimation;
    public string IdleAnimation => idleAnimation;

    #endregion
}
