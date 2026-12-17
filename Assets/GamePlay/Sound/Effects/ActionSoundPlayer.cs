using UnityEngine;

public enum ActionSoundCue
{
    Footstep,
    Dash,
}

[RequireComponent(typeof(AudioSource))]
public sealed class ActionSoundPlayer : MonoBehaviour
{
    private AudioSource audioSource;

    [SerializeField]   
    private AudioClip footstepClip;

    [SerializeField] 
    private AudioClip dashClip;
    
    void Start()
    {
        Init();
    }

    /// <summary>
    /// Plays a sound effect.
    /// </summary>
    /// <param name="cue">ActionSoundCue</param>
    public void Play(ActionSoundCue cue)
    {
        if (audioSource == null)
        {
            Init();
        }

        AudioClip clip = cue switch
        {
            ActionSoundCue.Footstep => footstepClip,
            ActionSoundCue.Dash => dashClip,
            _ => null
        };

        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        } 
    }

    /// <summary>
    /// Plays dash sound.
    /// </summary>
    public void PlayDash()
    {
        Play(ActionSoundCue.Dash);
    }

    /// <summary>
    /// Init class method.
    /// </summary>
    public void Init()
    {
        audioSource = GetComponent<AudioSource>();
    }
}
