using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ENIACAudio : MonoBehaviour
{
    public AudioSource ambienceSource;   // looped hum
    public AudioSource tickSource;       // optional for machine ticks (one-shot)
    public AudioClip humClip;
    public AudioClip machineTickClip;

    void Start()
    {
        if (ambienceSource != null && humClip != null)
        {
            ambienceSource.clip = humClip;
            ambienceSource.loop = true;
            ambienceSource.playOnAwake = false;
            ambienceSource.volume = 0.35f;
            ambienceSource.Play();
        }
    }

    public void PlayMachineTick()
    {
        if (tickSource != null && machineTickClip != null)
            tickSource.PlayOneShot(machineTickClip, 0.6f);
    }

    public void SetAmbienceVolume(float v)
    {
        if (ambienceSource != null) ambienceSource.volume = v;
    }
}
