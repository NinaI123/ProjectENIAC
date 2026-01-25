using UnityEngine;

public class AddButton : MonoBehaviour
{
    public Accumulator targetAccumulator;
    public Accumulator source;
    public ClockManager clock;
    public Color flashColor = Color.red;
    public float flashDuration = 0.2f;
    Material mat;
    Color origEmission;
    public void TriggerReset()
    {
        if (clock == null || targetAccumulator == null) return;

        clock.EnqueueInstruction(
            InstructionKind.Reset,
            () => targetAccumulator.ResetAccumulator()
        );

        Flash();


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

    //public void TriggerAdd()
    //{
    //    if (clock == null || target == null || source == null)
    //    {
    //        Debug.LogWarning("AddButton missing references");
    //        return;
    //    }

    //    Debug.Log("AddButton -> Instruction queued");

    //    clock.EnqueueInstruction(() =>
    //    {
    //        long sum = target.GetValue() + source.GetValue();
    //        target.SetValue(sum);
    //    });
    //}
}
