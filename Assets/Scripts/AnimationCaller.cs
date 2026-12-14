using UnityEngine;

public class AnimationCaller : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Animator animatorReference;
    public PlayerMovement movementRef;

    public AnimationCaller(Animator animator)
    {
        this.animatorReference = animator; //assigns temp var to construct
    }

    private void Start()
    {
      //fireForceIdle(); //forces idle animation on start
    }

    private void Update()
    {
        if (animatorReference != null && movementRef != null){ 
     

            if (movementRef.callAnimJump == true)
            {
                fireMCJump();
            }
            if (movementRef.callAnimRunRight == true)
            {
                fireMCRunningRight();
            }
            if (movementRef.callAnimRunLeft == true)
            {
                fireMCRunningLeft();
            }
            if (movementRef.callIsLasering == true)
            {
                fireMCLasering();
            }

            if (movementRef.callIsIdle == true)
            {
                fireForceIdle();
            }















        }
    }

    #region MC anim calls
    public void fireMCJump()
    {
        animatorReference.SetTrigger("IsJumping");
        movementRef.callAnimJump = false; //resets the bool to false after firing to make it fire exactly once
    }

    public void fireMCRunningRight()
    {
        animatorReference.SetTrigger("IsRunningRight");
        movementRef.callAnimRunRight = false;
    }
    public void fireMCRunningLeft()
    {
        animatorReference.SetTrigger("IsRunningLeft");
        movementRef.callAnimRunLeft = false;
    }

    public void fireMCLasering()
    {
        animatorReference.SetTrigger("IsLasering");
        movementRef.callIsLasering = false;
    }

   
    #endregion
    public void fireForceIdle()
    {
        animatorReference.SetBool("IdleTrue", true);
    }
}
