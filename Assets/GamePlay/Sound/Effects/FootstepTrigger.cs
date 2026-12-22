using UnityEngine;

[RequireComponent(typeof(ActionSoundPlayer))]
public class FootstepTrigger : MonoBehaviour
{
    [SerializeField, Min(0.05f)]
    private float stepInterval = 0.35f;

    [SerializeField]
    private ActionSoundPlayer soundPlayer;

    private ILocomotionState stateSource;
    private float timeUntilNextStep;

    void Update()
    {
        if (stateSource != null)
        {
            PlayFootSteps();
        }
    }

    /// <summary>
    /// Play foot step.
    /// 
    /// Sound is played as soon as the player starts walking, then every 0.35f or whatever value
    /// is set in the editor for stepInterval.
    /// </summary>
    private void PlayFootSteps()
    {
        if (!stateSource.IsGrounded || stateSource.PlanarSpeed <= 0.1f || stateSource.IsDashing)
        {
            timeUntilNextStep = 0f;
            return;
        }

        timeUntilNextStep -= Time.deltaTime;

        if (timeUntilNextStep <= 0f)
        {
            soundPlayer.Play(ActionSoundCue.Footstep);
            timeUntilNextStep = stepInterval;
        }
    }

    /// <summary>
    /// Init class method.
    /// </summary>
    /// <param name="stateSource">ILocomotionState</param>
    public void Init(ILocomotionState stateSource) {
        this.stateSource = stateSource;
    }
}