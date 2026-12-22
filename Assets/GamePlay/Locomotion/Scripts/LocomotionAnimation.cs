using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Manages all animation states and updates animator based on external input
/// or machine state.
/// </summary>
[RequireComponent(typeof(Animator))]
public class LocomotionAnimation : MonoBehaviour
{
    [SerializeField, Min(0)]
    private float failAnimationDelay = 0.08f;
    private float airboneTime;
    private Animator anim;
    private ILocomotionState stateSource;

    // Update is called once per frame
    void Update()
    {
        // update animation movement speed param.
        UpdateSpeedParam(stateSource.PlanarSpeed);

        // update animation falling or grounded.
        UpdateGroundedParam(stateSource.IsGrounded);

        // update animation dash action.
        UpdateDashAnim(stateSource.IsDashing);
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
        if (isGrounded)
        {
            airboneTime = 0f;
            anim.SetBool("Grounded", isGrounded);
            return;
        }

        airboneTime += Time.deltaTime;
        anim.SetBool("Grounded", airboneTime < failAnimationDelay);
    }

    /// <summary>
    /// Checks entity dash status.
    /// </summary>
    private void UpdateDashAnim(bool isDashing)
    {
        anim.SetBool("Dash", isDashing);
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
