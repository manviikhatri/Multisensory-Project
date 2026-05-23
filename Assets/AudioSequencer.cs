using UnityEngine;
using System.Collections.Generic;

[DisallowMultipleComponent]
public class PlaySequentialAudioOnGrabCollision : MonoBehaviour
{
    [System.Serializable]
    public class TagAudioPair
    {
        public string tag;
        public string audioName;
    }

    [Header("Phase 1: Sequential Audio")]
    public string[] sequentialAudioNames;

    [Header("Phase 2: Fallback Tag Audio")]
    public List<TagAudioPair> tagAudioPairs = new List<TagAudioPair>();

    [Header("Playback Settings")]
    public float cooldownSeconds = 0.25f;

    private float lastPlayTime = -999f;
    private bool sequenceCompleted = false;
    private int currentSequenceIndex = 0; // <— new

    UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable thisGrab;

    void Awake()
    {
        thisGrab = GetComponentInParent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        if (thisGrab == null)
            Debug.LogWarning($"[{name}] No XRGrabInteractable found on this object or parents. Script expects one.");
    }

    void OnTriggerEnter(Collider other) => HandleHit(other.gameObject);
    void OnCollisionEnter(Collision collision) => HandleHit(collision.gameObject);

    void HandleHit(GameObject otherObject)
    {
        var otherGrab = otherObject.GetComponentInParent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        if (otherGrab == null) return;

        if (thisGrab == null)
            thisGrab = GetComponentInParent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();

        bool thisSelected = thisGrab != null && thisGrab.isSelected;
        bool otherSelected = otherGrab != null && otherGrab.isSelected;

        if (thisSelected && otherSelected)
        {
            if (Time.time - lastPlayTime >= cooldownSeconds)
            {
                lastPlayTime = Time.time;

                // Phase 1: play one sequential clip per collision
                if (!sequenceCompleted)
                {
                    if (currentSequenceIndex < sequentialAudioNames.Length)
                    {
                        string clipName = sequentialAudioNames[currentSequenceIndex];
                        AudioManager.Play(clipName);
                        currentSequenceIndex++;

                        // If we've played the last clip, mark sequence completed
                        if (currentSequenceIndex >= sequentialAudioNames.Length)
                            sequenceCompleted = true;
                    }
                }
                // Phase 2: normal tag-based playback
                else
                {
                    string audioToPlay = GetAudioNameForTag(otherObject.tag);
                    if (!string.IsNullOrEmpty(audioToPlay))
                    {
                        Debug.Log($"[{name}] Playing fallback audio '{audioToPlay}' due to collision with {otherGrab.gameObject.name} (tag={otherObject.tag})");
                        AudioManager.Play(audioToPlay);
                    }
                }
            }
        }
    }

    string GetAudioNameForTag(string tag)
    {
        foreach (var pair in tagAudioPairs)
        {
            if (pair.tag == tag)
                return pair.audioName;
        }
        return null;
    }

    // Optional: reset sequence
    public void ResetSequence()
    {
        sequenceCompleted = false;
        currentSequenceIndex = 0;
    }
}