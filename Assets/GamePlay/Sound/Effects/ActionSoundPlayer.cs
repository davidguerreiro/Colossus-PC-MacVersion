using UnityEngine;

public enum ActionSoundCue
{
    Footstep,
    Dash,
    crossDoor,
}

[RequireComponent(typeof(AudioSource))]
public sealed class ActionSoundPlayer : MonoBehaviour
{
    private AudioSource audioSource;

    [Header("Action Sounds")]
    [SerializeField]   
    private AudioClip footstepClip;

    [SerializeField] 
    private AudioClip dashClip;

    [Header("Traverse Sounds")]
    [SerializeField] 
    private AudioClip crossDoorClip;
    
    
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
            ActionSoundCue.crossDoor => crossDoorClip,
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
    /// Play cross door sound.
    /// </summary>
    public void CrossDoor()
    {
        Play(ActionSoundCue.crossDoor);
    }

    /// <summary>
    /// Init class method.
    /// </summary>
    public void Init()
    {
        audioSource = GetComponent<AudioSource>();
    }
}
