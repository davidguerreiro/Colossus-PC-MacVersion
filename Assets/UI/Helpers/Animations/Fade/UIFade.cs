using UnityEngine;
using UnityEngine.Events;

public class UIFade : MonoBehaviour
{
    private static readonly int FadeInState = Animator.StringToHash("Base Layer.FadeIn");
    private static readonly int FadeOutState = Animator.StringToHash("Base Layer.FadeOut");

    [SerializeField] 
    private Animator animator;
    [SerializeField] 
    private UnityEvent onFadeInComplete;
    [SerializeField] 
    private UnityEvent onFadeOutComplete;

    /// <summary>
    /// Trigger Fade in animation.
    /// </summary>
    public void FadeIn()
    {
        animator.Play(FadeInState, 0, 0f);
    }

    /// <summary>
    /// Trigged fade out animation.
    /// </summary>
    public void FadeOut()
    {
        animator.Play(FadeOutState, 0, 0f);
    }

    /// <summary>
    /// Trigger fade in complete Unity Event.
    /// </summary>
    public void NotifyFadeInComplete()
    {
        onFadeInComplete?.Invoke();
    }

    /// <summary>
    /// Trigger fade out Unity Event.
    /// </summary>
    public void NotifyFadeOutComplete()
    {
        onFadeOutComplete?.Invoke();
    }
}
