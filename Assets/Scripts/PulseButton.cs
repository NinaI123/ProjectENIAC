using UnityEngine;
using System.Collections;

public class PulseButton : MonoBehaviour
{
    public Accumulator targetAccumulator;
    public ClockManager clock;

    public Renderer buttonRenderer;
    public Color pulseColor = Color.cyan;
    public float flashDuration = 0.2f;

    public PulseWire wireToA;

    Material mat;
    Color origEmission;

    void Start()
    {
        mat = buttonRenderer.material;
        origEmission = mat.GetColor("_EmissionColor");
    }
    public void TriggerPulse()
    {
        if (clock == null || targetAccumulator == null)
        {
            Debug.LogWarning("PulseButton missing clock or accumulator");
            return;
        }
        Debug.Log("PulseButton -> Instruction queued");

        clock.EnqueueInstruction(
            InstructionKind.Pulse,
            () => targetAccumulator.TriggerPulse()
        );

        Flash();
    }

    //public void TriggerPulse()
    //{
    //    if (clock == null || targetAccumulator == null)
    //    {
    //        Debug.LogWarning("PulseButton missing clock or accumulator");
    //        return;
    //    }

    //    Debug.Log("PulseButton -> Instruction queued");

    //    //  THIS IS THE KEY LINE
    //    clock.EnqueueInstruction(() =>
    //    {
    //        targetAccumulator.TriggerPulse();
    //    });

    //    Flash();

    //    if (wireToA != null)
    //        wireToA.TriggerPulse();
    //}

    void Flash()
    {
        StopAllCoroutines();
        StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", pulseColor);
        yield return new WaitForSeconds(flashDuration);
        mat.SetColor("_EmissionColor", origEmission);
    }
}
