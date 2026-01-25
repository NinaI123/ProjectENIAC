

using UnityEngine;
using System.Collections;
using System.Collections.Generic;
[RequireComponent(typeof(Renderer))]
public class Bulb3D : MonoBehaviour
{
    public Material onMat;          // previously onMaterial
    public Material offMat;         // previously offMaterial
    public Color emissionColor = new Color(1f, 0.85f, 0.2f);
    public float pulseDuration = 0.12f;
    public float pulseScale = 1.15f;

    public AudioClip tickClip;
    [Range(0f, 1f)] public float tickVolume = 0.9f;

    Renderer rend;
    Light glowLight;
    AudioSource audioSource;
    Vector3 originalScale;
    Coroutine pulseCoroutine;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        glowLight = GetComponentInChildren<Light>(true);
        audioSource = GetComponent<AudioSource>();
        originalScale = transform.localScale;

        if (rend != null && offMat != null) rend.material = offMat;
        if (glowLight != null) glowLight.intensity = 0f;
    }

    public void SetLit(bool lit, bool playFx = true)
    {
        if (rend == null) return;

        rend.material = lit && onMat != null ? onMat : offMat;

        if (lit)
        {
            EnableEmission(true);
            if (glowLight != null) StartCoroutine(LightPulseRoutine());
            if (playFx) PlayTick();
            StartPulse();
        }
        else
        {
            EnableEmission(false);
            if (glowLight != null) glowLight.intensity = 0f;
            StopPulse();
            transform.localScale = originalScale;
        }
    }

    void EnableEmission(bool enable)
    {
        var mat = rend.material;
        if (mat == null) return;

        if (mat.HasProperty("_EmissionColor"))
        {
            if (enable)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emissionColor);
            }
            else
            {
                mat.SetColor("_EmissionColor", Color.black);
                mat.DisableKeyword("_EMISSION");
            }
        }
    }

    IEnumerator LightPulseRoutine()
    {
        float t = 0f;
        float max = 1.2f;
        while (t < pulseDuration)
        {
            t += Time.deltaTime;
            float s = Mathf.Sin((t / pulseDuration) * Mathf.PI);
            if (glowLight != null) glowLight.intensity = s * max;
            yield return null;
        }
        if (glowLight != null) glowLight.intensity = 0f;
    }

    void PlayTick()
    {
        if (audioSource == null || tickClip == null) return;
        audioSource.PlayOneShot(tickClip, tickVolume);
    }

    void StartPulse()
    {
        if (pulseCoroutine != null) StopCoroutine(pulseCoroutine);
        pulseCoroutine = StartCoroutine(PulseScale());
    }

    void StopPulse()
    {
        if (pulseCoroutine != null) { StopCoroutine(pulseCoroutine); pulseCoroutine = null; }
    }

    IEnumerator PulseScale()
    {
        float elapsed = 0f;
        while (elapsed < pulseDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Sin((elapsed / pulseDuration) * Mathf.PI);
            transform.localScale = originalScale * Mathf.Lerp(1f, pulseScale, t);
            yield return null;
        }
        transform.localScale = originalScale;
        pulseCoroutine = null;
    }
}

