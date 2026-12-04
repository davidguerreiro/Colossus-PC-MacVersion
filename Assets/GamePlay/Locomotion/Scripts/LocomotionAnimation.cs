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
    private ILocomotionSpeed speedSource;

    // Update is called once per frame
    void Update()
    {
        // update animation movement speed param.
        UpdateSpeedParam(speedSource.PlanarSpeed);
    }

    private void UpdateSpeedParam(float speed)
    {
        anim.SetFloat("Speed", speed);
    }

    /// <summary>
    /// Init class method.
    /// </summary>
    public void Init(ILocomotionSpeed speedSource)
    {
        anim = GetComponent<Animator>();
        this.speedSource = speedSource;
    }
}
