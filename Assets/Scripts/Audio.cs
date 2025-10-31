
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Clips")]
    public AudioClip themeMusic; 
    public AudioClip coinSFX; 
    public AudioClip boostSFX; 
    public AudioClip checkpointSFX; 
    public AudioClip deathSFX; 

    [Header("Audio Sources")]
    public AudioSource musicSource; 
    public AudioSource effectSource; 

    void Awake()
    {
        if (musicSource == null)
        {
            Debug.LogError("AudioManager: Thiếu 'Music Source' (AudioSource)!", this);
            return;
        }
        if (effectSource == null)
        {
            Debug.LogError("AudioManager: Thiếu 'Effect Source' (AudioSource)!", this);
            return;
        }

        PlayMusic(themeMusic); 
    }

    public void PlayMusic(AudioClip musicTrack)
    {
        
        SetAndPlayMusicTrack(musicTrack); 
    }

   
    public void PlaySoundEffect(AudioClip sfxClip)
    {
      
        PlayEffectOneShot(sfxClip); 
    }

    
    private void SetAndPlayMusicTrack(AudioClip musicClip)
    {
        if (musicClip == null)
        {
            Debug.LogWarning("SetAndPlayMusicTrack: Không thể phát nhạc, AudioClip bị null.");
            return;
        }

        if (musicSource.clip == musicClip && musicSource.isPlaying)
        {
          
            return;
        }

        musicSource.clip = musicClip;
        musicSource.loop = true;
        musicSource.Play();
    }

    
    private void PlayEffectOneShot(AudioClip sfxClip)
    {
        if (sfxClip == null)
        {
            Debug.LogWarning("PlayEffectOneShot: Không thể phát SFX, AudioClip bị null.");
            return;
        }

        effectSource.PlayOneShot(sfxClip);
    }
}