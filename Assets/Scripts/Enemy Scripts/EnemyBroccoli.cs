
using UnityEngine;

public class EnemyBroccoli : EnemyBase
{
    [SerializeField] private BrocaliAnimationCaller animation;

    protected override void PlayHitAnimation()
    {
        animation.PlayHitAnimation();
    }
}
