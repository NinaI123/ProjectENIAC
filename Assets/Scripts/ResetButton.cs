using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetButton : MonoBehaviour
{
    public Accumulator targetAccumulator;
    public Renderer buttonRenderer;
    public Color flashColor = Color.red;
    public float flashDuration = 0.2f;
    public ClockManager clock;

    Material mat;
    Color origEmission;

    void Start()
    {
        mat = buttonRenderer.material;
        origEmission = mat.GetColor("_EmissionColor");
    }
    public void TriggerReset()
    {
        if (clock == null || targetAccumulator == null)
        {
            Debug.Log("ResetButton missing clock or accumulator");
            return;
        }
        Debug.Log("ResetButton -> Instruction queued");
        clock.EnqueueInstruction(
            InstructionKind.Reset,
            () => targetAccumulator.ResetAccumulator()
        );

        Flash();
    }

    //public void TriggerReset()
    //{
    //    if (clock == null || targetAccumulator == null)
    //    {
    //        Debug.LogWarning("ResetButton missing clock or accumulator");
    //        return;
    //    }

    //    Debug.Log("ResetButton -> Instruction queued");

    //    clock.EnqueueInstruction(() =>
    //    {
    //        targetAccumulator.ResetAccumulator();
    //    });

    //    Flash();
    //}

    void Flash()
    {
        StopAllCoroutines();
        StartCoroutine(FlashRoutine());
    }

    System.Collections.IEnumerator FlashRoutine()
    {
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", flashColor);
        yield return new WaitForSeconds(flashDuration);
        mat.SetColor("_EmissionColor", origEmission);
    }
}
