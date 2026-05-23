using UnityEngine;
using System.Collections.Generic;

[DisallowMultipleComponent]
public class PlayAudioOnGrabCollision : MonoBehaviour
{
    [System.Serializable]
    public class TagAudioPair
    {
        public string tag;         // Tag to check
        public string audioName;   // Audio clip name to play
    }

    [Header("Audio Mappings")]
    public List<TagAudioPair> tagAudioPairs = new List<TagAudioPair>();

    [Header("Playback")]
    [Tooltip("Minimum seconds between plays to avoid spam")]
    public float cooldownSeconds = 0.25f;

    float lastPlayTime = -999f;
    UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable thisGrab;

    void Awake()
    {
        thisGrab = GetComponentInParent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        if (thisGrab == null)
            Debug.LogWarning($"[{name}] No XRGrabInteractable found on this object or parents. Script expects one.");
    }

    void OnTriggerEnter(Collider other)
    {
        HandleHit(other.gameObject, "TriggerEnter");
    }

    void OnCollisionEnter(Collision collision)
    {
        HandleHit(collision.gameObject, "CollisionEnter");
    }

    void HandleHit(GameObject otherObject, string source)
    {
        var otherGrab = otherObject.GetComponentInParent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        if (otherGrab == null) return;

        if (thisGrab == null)
            thisGrab = GetComponentInParent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();

        bool thisSelected = thisGrab != null && thisGrab.isSelected;
        bool otherSelected = otherGrab != null && otherGrab.isSelected;

        // Both must be grabbed
        if (thisSelected && otherSelected)
        {
            if (Time.time - lastPlayTime >= cooldownSeconds)
            {
                string audioToPlay = GetAudioNameForTag(otherObject.tag);
                if (!string.IsNullOrEmpty(audioToPlay))
                {
                    lastPlayTime = Time.time;
                    Debug.Log($"[{name}] Playing audio '{audioToPlay}' due to collision with {otherGrab.gameObject.name} (tag={otherObject.tag})");
                    AudioManager.Play(audioToPlay);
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
}