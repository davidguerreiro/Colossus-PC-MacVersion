using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Manages all animation states and updates animator based on external input
/// or machine state.
/// </summary>
[RequireComponent(typeof(Animator))]
public class LocomotionAnimation : MonoBehaviour
{
    private Animator anim;
    private ILocomotionState stateSource;

    // Update is called once per frame
    void Update()
    {
        // update animation movement speed param.
        UpdateSpeedParam(stateSource.PlanarSpeed);

        // update animation falling or grounded.
        UpdateGroundedParam(stateSource.IsGrounded);
    }

    /// <summary>
    /// Updates animation speed parameter based on source speed.
    /// </summary>
    /// <param name="speed">float</param>
    private void UpdateSpeedParam(float speed)
    {
        anim.SetFloat("Speed", speed);
    }

    /// <summary>
    /// Updates grounded animation parameter based on source
    /// isGrounded.
    /// </summary>
    /// <param name="isGrounded">bool</param>
    private void UpdateGroundedParam(bool isGrounded)
    {
        anim.SetBool("Grounded", isGrounded);
    }

    /// <summary>
    /// Init class method.
    /// </summary>
    public void Init(ILocomotionState stateSource)
    {
        anim = GetComponent<Animator>();
        this.stateSource = stateSource;
    }
}
