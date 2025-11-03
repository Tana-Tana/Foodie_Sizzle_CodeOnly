using System.Collections.Generic;
using Spine;
using Spine.Unity;
using UnityEngine;
using AnimationState = Spine.AnimationState;

public class SpineUIAnimationController : MonoBehaviour
{
    [SerializeField] private SkeletonGraphic skeletonGraphic;

    [SerializeField, Tooltip("Check if loop idle animation after finish playing queue animation or not")]
    private bool loopIdleAnim;

    [SerializeField, SpineAnimation(dataField = nameof(skeletonGraphic))]
    private string idleAnimation;

    [SerializeField, SpineAnimation(dataField = nameof(skeletonGraphic))]
    private List<string> listAnimationToQueue = new List<string>();

    [SerializeField] private bool playOnStart = true;

    public SkeletonGraphic SkeletonGraphic
    {
        get => skeletonGraphic;
        set => skeletonGraphic = value;
    }

    private void Start()
    {
        if (playOnStart)
        {
            if (listAnimationToQueue.Count > 0)
                skeletonGraphic.AnimationState.SetAnimation(0, listAnimationToQueue[0], false);
            for (var i = 1; i < listAnimationToQueue.Count; i++)
            {
                skeletonGraphic.AnimationState.AddAnimation(0, listAnimationToQueue[i], false, 0);
            }

            if (loopIdleAnim)
            {
                skeletonGraphic.AnimationState.AddAnimation(0, idleAnimation, true, 0);
            }
        }
    }

    /// <summary>
    /// Set skin for this skeleton animation
    /// </summary>
    /// <param name="skeletonDataAsset">Skeleton data asset</param>
    /// <param name="skin">Initial skin name</param>
    /// <param name="animation">Starting animation</param>
    public void SetSkinAndAnimation(SkeletonDataAsset skeletonDataAsset, string skin, string animation)
    {
        // skeletonGraphic.Clear();
        skeletonGraphic.skeletonDataAsset = skeletonDataAsset;
        skeletonGraphic.initialSkinName = skin;
        skeletonGraphic.Initialize(true);
        skeletonGraphic.AnimationState.SetAnimation(0, animation, true);
    }

    /// <summary>
    /// Set skin for this skeleton animation
    /// </summary>
    public void SetSkin(string skin)
    {
        skeletonGraphic.initialSkinName = skin;
        skeletonGraphic.Initialize(true);
    }

    /// <summary>
    /// Play an animation
    /// </summary>
    /// <param name="animation">Animation name</param>
    /// <param name="loop">Loop or play once</param>
    /// <param name="onCompleteCallback">Call back function after play animation</param>
    /// <param name="trackIndex">Play animation from this track</param>
    public void SetAnimation(string animation, bool loop, AnimationState.TrackEntryDelegate onCompleteCallback = null,
        AnimationState.TrackEntryEventDelegate trackEntryEvent = null, int trackIndex = 0)
    {
        TrackEntry trackEntry = skeletonGraphic.AnimationState.SetAnimation(trackIndex, animation, loop);
        if (onCompleteCallback != null) trackEntry.Complete += onCompleteCallback;
        if (trackEntryEvent != null) trackEntry.Event += trackEntryEvent;
    }

    /// <summary>
    /// Play animation by Queue
    /// </summary>
    public void PlayAnimationWithInitialSetup()
    {
        if (listAnimationToQueue.Count > 0)
            skeletonGraphic.AnimationState.SetAnimation(0, listAnimationToQueue[0], false);
        for (var i = 1; i < listAnimationToQueue.Count; i++)
        {
            skeletonGraphic.AnimationState.AddAnimation(0, listAnimationToQueue[i], false, 0);
        }

        if (loopIdleAnim)
        {
            skeletonGraphic.AnimationState.AddAnimation(0, idleAnimation, true, 0);
        }
    }

    /// <summary>
    /// Play an animation after current animation end
    /// </summary>
    /// <param name="animation">Animation name</param>
    /// <param name="loop">Loop or play once</param>
    /// <param name="onCompleteCallback">Call back function after play animation</param>
    /// <param name="trackIndex">Play animation from this track</param>
    /// <param name="delay">Delay time, in seconds</param>
    public void AddAnimation(string animation, bool loop, AnimationState.TrackEntryDelegate onCompleteCallback = null,
        AnimationState.TrackEntryEventDelegate trackEntryEvent = null, int trackIndex = 0, float delay = 0)
    {
        TrackEntry trackEntry = skeletonGraphic.AnimationState.AddAnimation(trackIndex, animation, loop, delay);
        if (onCompleteCallback != null) trackEntry.Complete += onCompleteCallback;
        if (trackEntryEvent != null) trackEntry.Event += trackEntryEvent;
    }

    /// <summary>
    /// Set time scale value of animation
    /// </summary>
    public void SetTimeScale(float scale)
    {
        skeletonGraphic.timeScale = scale;
    }


#if UNITY_EDITOR
    private void OnValidate()
    {
        if (skeletonGraphic == null) skeletonGraphic = GetComponent<SkeletonGraphic>();
    }
#endif
}