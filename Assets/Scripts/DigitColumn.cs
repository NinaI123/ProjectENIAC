

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DigitColumn : MonoBehaviour
{
    public Bulb3D[] bulbs = new Bulb3D[10];  // Array of 10 bulbs representing digits 0–9
    private int currentDigit = -1;           // Tracks which digit is currently lit

    /// <summary>
    /// Lights up the bulb corresponding to the given digit.
    /// Turns off the previously lit bulb if needed.
    /// </summary>
    /// <param name="digit">Digit to display (0–9)</param>
    /// <param name="playFx">Whether to play pulse effects</param>
    public void SetDigit(int digit, bool playFx = true)
    {
        if (digit < 0 || digit > 9) return;
        if (currentDigit == digit) return;

        // Turn off previous bulb
        if (currentDigit >= 0)
            bulbs[currentDigit].SetLit(false, false);

        // Turn on new bulb
        bulbs[digit].SetLit(true, playFx);
        currentDigit = digit;
    }

    /// <summary>
    /// Turns off the currently lit bulb and resets the column.
    /// </summary>
    public void ResetColumn()
    {
        if (currentDigit >= 0)
            bulbs[currentDigit].SetLit(false, false);
        currentDigit = -1;
    }
}
