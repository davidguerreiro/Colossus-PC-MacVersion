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

    // Update is called once per frame
    void Update()
    {
        
    }

    private void UpdateSpeedParam(float speed)
    {
        anim.SetFloat("Speed", speed);
    }

    /// <summary>
    /// Init class method.
    /// </summary>
    public void Init()
    {
        anim = GetComponent<Animator>();
    }
}
