using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class RemoveMeshInGameplay : MonoBehaviour
{
    private MeshRenderer renderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Init();
        RemoveRendererOnGameplay();
    }

    /// <summary>
    /// Remove renderer component during gameplay.
    /// </summary>
    private void RemoveRendererOnGameplay()
    {
        if (renderer == null)
        {
            return;
        }

        renderer.enabled = false;
    }

    /// <summary>
    /// Init class method.
    /// </summary>
    private void Init()
    {
        renderer = GetComponent<MeshRenderer>();    
    } 
}
