using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AccumulatorDisplay : MonoBehaviour
{
    public DigitColumn[] columns; // assign in Inspector, rightmost = ones

    public void ShowValue(int value)
    {
        int col = 0;
        while (value > 0 && col < columns.Length)
        {
            int digit = value % 10;
            columns[col].SetDigit(digit);
            value /= 10;
            col++;
        }

        // Clear remaining columns
        for (; col < columns.Length; col++)
            columns[col].ResetColumn();
    }
}
