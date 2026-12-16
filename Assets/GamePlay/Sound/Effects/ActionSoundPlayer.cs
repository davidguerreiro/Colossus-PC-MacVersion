using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ActionSoundPlayer : MonoBehaviour
{
    // continue implementation from here -- check conversarion with codex
    private AudioSource audioSource;

    /// <summary>
    /// Init class method.
    /// </summary>
    public void Init()
    {
        audioSource = GetComponent<AudioSource>();
    }
}
