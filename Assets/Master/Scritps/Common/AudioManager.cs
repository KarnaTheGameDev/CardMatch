using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioClip flipClip;
    public AudioClip matchClip;
    public AudioClip mismatchClip;
    public AudioClip gameOverClip;

    private AudioSource source;

    void Awake()
    {
        Instance = this;
        source = GetComponent<AudioSource>();
    }

    public void PlayFlip() => source.PlayOneShot(flipClip);
    public void PlayMatch() => source.PlayOneShot(matchClip);
    public void PlayMismatch() => source.PlayOneShot(mismatchClip);
    public void PlayGameOver() => source.PlayOneShot(gameOverClip);
}