using UnityEngine;

[CreateAssetMenu(fileName = "AnimationCaller", menuName = "Scriptable Objects/AnimationCaller")]
public class AnimationCaller : ScriptableObject
{
    [SerializeField] private Animator animatorReference;

    public AnimationCaller(Animator animator)
    {
        this.animatorReference = animator; //assigns temp var to construct
    }

    #region MC anim calls
    public void fireMCJump()
    {
        animatorReference.SetTrigger("IsJumping");
    }

    public void fireMCRunningRight()
    {
        animatorReference.SetTrigger("IsRunningRight");
    }

    public void fireMCLasering()
    {
        animatorReference.SetTrigger("IsLasering");
    }

    public void fireMCRunningLeft()
    {
        animatorReference.SetTrigger("IsRunningLeft");
    }
    #endregion
    public void fireForceIdle()
    {
        animatorReference.SetBool("IdleTrue", true);
    }
}
