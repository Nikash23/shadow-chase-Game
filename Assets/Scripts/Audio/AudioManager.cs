using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource[] sfxPool;
    [SerializeField] private AudioMixerGroup sfxGroup;

    private int poolIndex;

    private void Awake()
    {
        Instance = this;
        foreach (var s in sfxPool)
        {
            s.outputAudioMixerGroup = sfxGroup;
            s.playOnAwake = false;
        }
    }

    // 3D sound at a world position
    public void PlaySFX(AudioClip clip, Vector3 position, float volume = 1f)
    {
        Play(clip, position, volume, 1f);
    }

    // 2D sound (UI, win/lose jingles)
    public void PlaySFX2D(AudioClip clip, float volume = 1f)
    {
        Play(clip, Vector3.zero, volume, 0f);
    }

    private void Play(AudioClip clip, Vector3 position, float volume, float spatialBlend)
    {
        if (clip == null || sfxPool.Length == 0) return;

        AudioSource source = sfxPool[poolIndex];
        poolIndex = (poolIndex + 1) % sfxPool.Length;

        source.transform.position = position;
        source.clip = clip;
        source.volume = volume;
        source.spatialBlend = spatialBlend;
        source.Play();
    }
}
