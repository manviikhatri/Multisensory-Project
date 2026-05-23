using UnityEngine;
using System;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Serializable]
    public class Sound
    {
        public string name;
        public AudioClip clip;
        [Range(0f, 1f)]
        public float volume = 1f;
    }

    [Header("Audio Settings")]
    public AudioSource audioSourcePrefab;
    public List<Sound> sounds = new List<Sound>();

    private Dictionary<string, Sound> soundDict;
    private Dictionary<string, AudioSource> activeSources = new Dictionary<string, AudioSource>();

    public static event Action<string> OnPlaySound;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        soundDict = new Dictionary<string, Sound>();
        foreach (var s in sounds)
        {
            soundDict[s.name] = s;
        }

        OnPlaySound += PlaySound;
    }

    private void OnDestroy()
    {
        OnPlaySound -= PlaySound;
    }

    private void PlaySound(string soundName)
    {
        if (soundDict.TryGetValue(soundName, out var s))
        {
            // If already playing, stop and remove
            if (activeSources.TryGetValue(soundName, out var existingSrc))
            {
                Destroy(existingSrc.gameObject);
                activeSources.Remove(soundName);
            }

            AudioSource src = Instantiate(audioSourcePrefab, transform);
            src.clip = s.clip;
            src.volume = s.volume;
            src.Play();

            activeSources[soundName] = src;

            // Auto-clean when finished
            Destroy(src.gameObject, s.clip.length);
            StartCoroutine(RemoveSourceWhenDone(soundName, s.clip.length));
        }
        else
        {
            Debug.LogWarning("AudioManager: Sound " + soundName + " not found!");
        }
    }

    private System.Collections.IEnumerator RemoveSourceWhenDone(string soundName, float delay)
    {
        yield return new WaitForSeconds(delay);
        activeSources.Remove(soundName);
    }

    public static void Play(string soundName)
    {
        OnPlaySound?.Invoke(soundName);
    }

    // 🟢 New Stop method
    public static void Stop(string soundName)
    {
        if (Instance != null && Instance.activeSources.TryGetValue(soundName, out var src))
        {
            Instance.StopSoundInternal(soundName, src);
        }
    }

    private void StopSoundInternal(string soundName, AudioSource src)
    {
        if (src != null)
        {
            src.Stop();
            Destroy(src.gameObject);
        }
        activeSources.Remove(soundName);
    }
}