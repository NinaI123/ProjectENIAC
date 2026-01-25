using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DigitWheel : MonoBehaviour
{
    public TMP_Text textMesh;
    [Range(0, 9)] public int digitValue = 0;

    void Awake()
    {
        if (textMesh == null)
            textMesh = GetComponent<TMP_Text>();
        UpdateVisual();
    }

    /// Increment by 1 and return 1 if carry occurs.
    public int IncrementAndReturnCarry()
    {
        digitValue++;
        int carry = 0;
        if (digitValue >= 10)
        {
            digitValue = 0;
            carry = 1;
        }
        UpdateVisual();
        Flash();
        return carry;
    }

    /// **Set a specific digit directly (0–9).**
    public void SetDigit(int v)
    {
        digitValue = Mathf.Clamp(v, 0, 9);
        UpdateVisual();
    }

    public void ResetDigit()
    {
        digitValue = 0;
        UpdateVisual();
    }

    public void UpdateVisual()
    {
        if (textMesh != null)
            textMesh.text = digitValue.ToString();
    }

    void Flash()
    {
        if (textMesh == null) return;
        StopAllCoroutines();
        StartCoroutine(FlashRoutine());
    }

    System.Collections.IEnumerator FlashRoutine()
    {
        var orig = textMesh.color;
        textMesh.color = Color.yellow;
        yield return new WaitForSeconds(0.1f);
        textMesh.color = orig;
    }
}
