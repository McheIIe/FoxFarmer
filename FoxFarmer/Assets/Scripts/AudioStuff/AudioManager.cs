using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [System.Serializable]
    public struct SoundEffect
    {
        public string name;
        public AudioClip[] clip;
    }

    public List<SoundEffect> sfxList;
    public AudioMixerGroup sfxGroup;

    private AudioSource source;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        source = GetComponent<AudioSource>();

        if (source != null && sfxGroup != null)
        {
            source.outputAudioMixerGroup = sfxGroup;
        }
    }

    public void PlaySFX(string name)
    {
        SoundEffect sfx = sfxList.Find(s => s.name == name);
        if (sfx.clip != null && sfx.clip.Length > 0)
        {
            AudioClip randomClip = sfx.clip[UnityEngine.Random.Range(0, sfx.clip.Length)];
            source.PlayOneShot(randomClip);
        }
        else
        {
            Debug.LogWarning($"Sound effect '{name}' not found!");
        }
    }

    public void PlayFootstep(AudioClip clip, float volume, float pitch)
    {
        if (clip != null && source != null)
        {
            source.pitch = pitch;
            source.PlayOneShot(clip, volume);
        }
        else
        {
            Debug.LogWarning("Footstep clip is null!");
        }
    }

    public void PlayLoopingSFX(string name)
    {
        SoundEffect sfx = sfxList.Find(s => s.name == name);
        if (sfx.clip != null && sfx.clip.Length > 0)
        {
            source.clip = sfx.clip[0];
            source.loop = true;
            source.Play();
        }
    }

    public void StopLoopingSFX()
    {
        if (source != null)
        {
            source.Stop();
            source.loop = false;
        }
    }

}
