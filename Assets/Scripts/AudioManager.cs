using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Música de Fons")]
    public AudioClip backgroundMusic;
    public AudioClip menuMusic;
    private AudioSource bgmSource;

    [Header("Clips del Jugador")]
    public AudioClip fallingSound;
    public AudioClip winSound;
    public AudioClip breakTileSound;
    public AudioClip moveSound;
    public AudioClip buttonSound;
    public AudioClip splitSound;
    public AudioClip menuOptionSound;

    private AudioSource lastPlayedUniqueAudioSource = null;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            bgmSource = gameObject.AddComponent<AudioSource>();

            bgmSource.loop = true;          // musica en bucle
            bgmSource.playOnAwake = false;
            bgmSource.spatialBlend = 0.0f;  // audio 2D (evitamos sonidos leves por tema posicional)
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayMenuMusic()
    {
        if (menuMusic == null)
        {
            Debug.LogWarning("AudioManager: No hi ha musica de menu");
            return;
        }
        if (bgmSource.isPlaying && bgmSource.clip == menuMusic)
        {
            return;
        }
        bgmSource.clip = menuMusic;
        bgmSource.volume = 0.5f;
        bgmSource.Play();
    }

    public void StopMenuMusic()
    {
        bgmSource.Stop();
    }

    public void PlayBackgroundMusic()
    {
        if (backgroundMusic == null)
        {
            Debug.LogWarning("AudioManager: No hi ha musica de fons");
            return;
        }

        if (bgmSource.isPlaying && bgmSource.clip == backgroundMusic)
        {
            return;
        }

        bgmSource.clip = backgroundMusic;
        bgmSource.volume = 0.1f;
        bgmSource.Play();
    }

    public void StopBackgroundMusic()
    {
        bgmSource.Stop();
    }

    public void PlayUniqueSound(AudioClip clipToPlay, Vector3 position, float volum)
    {
        if (clipToPlay == null) return;

        GameObject soundObject = new GameObject("UniqueSound_" + clipToPlay.name);
        soundObject.transform.position = position;

        AudioSource source = soundObject.AddComponent<AudioSource>();
        source.clip = clipToPlay;
        source.spatialBlend = 0.0f; // audio 2D (evitamos sonidos leves por tema posicional)
        source.volume = volum;
        source.Play();

        if (lastPlayedUniqueAudioSource != null && lastPlayedUniqueAudioSource.isPlaying)
        {
            Destroy(lastPlayedUniqueAudioSource.gameObject);
        }
        lastPlayedUniqueAudioSource = source;

        float duration = clipToPlay.length;
        if (duration < 0.1f)
        {
            duration = 0.1f;
        }
        Destroy(soundObject, duration);
    }

    public void StopUniqueSound()
    {
        if (lastPlayedUniqueAudioSource != null && lastPlayedUniqueAudioSource.isPlaying)
        {
            Destroy(lastPlayedUniqueAudioSource.gameObject);
            lastPlayedUniqueAudioSource = null;
        }
    }

    public void PlayMenuOptionSound(Vector3 position)
    {
        PlayUniqueSound(menuOptionSound, position, 1f);
    }

    public void PlayMoveSound(Vector3 position)
    {
        PlayUniqueSound(moveSound, position, 1f);
    }

    public void PlayFallingSound(Vector3 position)
    {
        StopBackgroundMusic();
        PlayUniqueSound(fallingSound, position, 1f);
    }

    public void PlayBreakTileSound(Vector3 position)
    {
        StopBackgroundMusic();
        PlayUniqueSound(breakTileSound, position, 1f);
    }

    public void PlayWinSound(Vector3 position)
    {
        StopBackgroundMusic();
        PlayUniqueSound(winSound, position, 1f);
    }

    public void PlayButtonSound(Vector3 position)
    {
        PlayUniqueSound(buttonSound, position, 1f);
    }

    public void PlaySplitSound(Vector3 position)
    {
        PlayUniqueSound(splitSound, position, 1f);
    }
}