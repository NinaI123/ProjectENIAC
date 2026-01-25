using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClickSelectAccumulator : MonoBehaviour
{
    public Accumulator myAccumulator;      // The accumulator this script is attached to
    public AccumulatorAdder AdderManager;  // Reference to the central adder manager

    void OnMouseDown()
    {
        if (AdderManager != null && myAccumulator != null)
        {
            AdderManager.SelectAccumulator(myAccumulator);
        }
        else
        {
            Debug.LogWarning("AdderManager or Accumulator not set on ClickSelectAccumulator.");
        }
    }
}

