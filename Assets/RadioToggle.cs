using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class XRAudioToggle : MonoBehaviour
{
    public AudioSource audioSource;              // assign in inspector
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable interactable;     // the interactable you’re clicking

    private void Awake()
    {
        interactable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable>();
        // Subscribe to “select” (trigger pressed) event
        interactable.selectEntered.AddListener(OnSelectEntered);
    }

    private void OnDestroy()
    {
        interactable.selectEntered.RemoveListener(OnSelectEntered);
    }

    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        if (audioSource == null) return;

        if (audioSource.isPlaying)
        {
            audioSource.Pause();
        }
        else
        {
            audioSource.Play();
        }
    }
}