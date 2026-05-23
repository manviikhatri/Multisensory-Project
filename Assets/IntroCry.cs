using UnityEngine;

[DisallowMultipleComponent]
public class PlayIntroAudioOnStart : MonoBehaviour
{
    [Header("Intro Audio")]
    [Tooltip("Audio clip name from AudioManager to play on Start")]
    public string introAudioName;

    // we just track if we've already stopped it
    private bool hasStopped = false;

    void Start()
    {
        if (!string.IsNullOrEmpty(introAudioName))
        {
            Debug.Log($"[PlayIntroAudioOnStart] Playing intro audio: {introAudioName}");
            AudioManager.Play(introAudioName); // your AudioManager's Play returns void
        }
        else
        {
            Debug.LogWarning("[PlayIntroAudioOnStart] No introAudioName set.");
        }
    }

    /// <summary>
    /// Call this from another script (or collision event) to stop the intro audio.
    /// </summary>
    public void StopIntro()
    {
        if (!hasStopped && !string.IsNullOrEmpty(introAudioName))
        {
            hasStopped = true;
            Debug.Log("[PlayIntroAudioOnStart] Stopping intro audio");
            AudioManager.Stop(introAudioName); // your AudioManager's Stop
        }
    }
}