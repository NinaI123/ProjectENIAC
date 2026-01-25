using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AccumulatorAdder : MonoBehaviour
{
    public Accumulator sourceAccumulator;
    public Accumulator targetAccumulator;

    public void SelectAccumulator(Accumulator acc)
    {
        if (sourceAccumulator == null)
        {
            sourceAccumulator = acc;
            acc.Highlight(true);
            Debug.Log($"Selected SOURCE: {acc.name} with value {acc.GetValue()}");
            //FindObjectOfType<TutorialManager>().ShowMessage("Accumulator A selected. Click Add to combine with B.");

        }
        else if (targetAccumulator == null && acc != sourceAccumulator)
        {
            targetAccumulator = acc;
            acc.Highlight(true);
            Debug.Log($"Selected TARGET: {acc.name} with value {acc.GetValue()}");
        }
        else
        {
            ClearSelection();
            sourceAccumulator = acc;
            acc.Highlight(true);
            Debug.Log($"Re-selected SOURCE: {acc.name} with value {acc.GetValue()}");
        }
    }


    public void AddValues()
    {
        if (sourceAccumulator == null || targetAccumulator == null)
        {
            Debug.LogWarning("Select both source and target accumulators first!");
            return;
        }

        long srcVal = sourceAccumulator.GetValue();
        long tgtVal = targetAccumulator.GetValue();
        long sum = srcVal + tgtVal;

        targetAccumulator.SetValue(sum);

        Debug.Log($"{targetAccumulator.name} = {srcVal} + {tgtVal} = {sum}");

        ClearSelection();
    }


    public void ClearSelection()
    {
        if (sourceAccumulator != null) sourceAccumulator.Highlight(false);
        if (targetAccumulator != null) targetAccumulator.Highlight(false);
        sourceAccumulator = null;
        targetAccumulator = null;
    }
}
