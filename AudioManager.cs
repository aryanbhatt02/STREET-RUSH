using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    
    public static AudioManager instance;

    [SerializeField] AudioClip buttonSfx;
    [SerializeField] AudioClip mainMenuMusic;
    [SerializeField] AudioClip level01Music;
    [SerializeField] AudioClip rainMusic;

    private AudioSource musicSource;
    private AudioSource uiSource;
    private AudioSource rainSource;

    private void Awake()
    {
        if(instance != null)
        {
            Destroy(gameObject);
            return;
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        AudioSource[] source = GetComponents<AudioSource>();
        musicSource = source[0];
        uiSource = source[1];
        rainSource = source[2];

        Application.targetFrameRate = 60;
        
    }

    public void PlayMenuMusic()
    {
        if(musicSource.isPlaying&&musicSource.clip == mainMenuMusic)
        {
            musicSource.Stop();
            return;
        }
        musicSource.clip = mainMenuMusic;
        musicSource.playOnAwake = true;
        musicSource.loop = true;
        musicSource.volume = 0.2f;
        musicSource.Play();

    }

    public void PlayLevel01Music()
    {
        musicSource.clip = level01Music;        
        musicSource.playOnAwake = true;
        musicSource.loop = true;
        musicSource.volume = 0.2f;
        musicSource.Play();
    }
    public void Level01RainingMusic()
    {
        rainSource.clip = rainMusic;
        rainSource.playOnAwake = true;
        rainSource.loop = true;
        rainSource.volume = 0.3f;
        rainSource.Play();
    }

    public void PlayButtonSound()
    {
        uiSource.volume = 0.7f;
        uiSource.PlayOneShot(buttonSfx);

    }

    public void StopLevel01Music()
    {
        if (musicSource.isPlaying)
        {
            musicSource.Stop();
            rainSource.Stop();
        }
    }

}
