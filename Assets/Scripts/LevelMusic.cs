using UnityEngine;

/// <summary>
/// Music of the level. It lasts exactly as long as the game, so it is started
/// together with the timer.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class LevelMusic : MonoBehaviour
{
    private AudioSource _source;

    private void Awake()
    {
        _source = GetComponent<AudioSource>();
        // Loaded ahead, otherwise the music would start late on the timer
        _source.clip.LoadAudioData();
    }

    public void Play()
    {
        _source.Play();
    }
}
