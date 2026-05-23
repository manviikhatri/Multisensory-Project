using UnityEngine;

public class InvokeAudioManager : MonoBehaviour
{
    [Header("Sound name to play (must exist in AudioManager)")]
    public string soundName;

    [Header("When to play")]
    public bool playOnStart = false;
    public bool playOnTriggerEnter = false;
    public bool playOnCollisionEnter = false;

    private void Start()
    {
        if (playOnStart)
        {
            Play();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (playOnTriggerEnter)
        {
            Play();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (playOnCollisionEnter)
        {
            Play();
        }
    }

    // Public so you can call from UI buttons or animation events
    public void Play()
    {
        if (!string.IsNullOrEmpty(soundName))
        {
            AudioManager.Play(soundName);
        }
        else
        {
            Debug.LogWarning($"{gameObject.name}: No soundName set for InvokeAudioManager.");
        }
    }
}