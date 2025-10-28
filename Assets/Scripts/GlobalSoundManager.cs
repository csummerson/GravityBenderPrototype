using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlobalSoundManager : MonoBehaviour
{
    public static GlobalSoundManager Instance { get; private set; }

    public AudioClip[] soundList;
    AudioSource audioSource;

    void Start()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        audioSource = GetComponent<AudioSource>();
    }
    

    public static void PlaySound(AudioClip sound, float volume = 1)
    {
        Instance.audioSource.PlayOneShot(sound, 1);
    }
}
