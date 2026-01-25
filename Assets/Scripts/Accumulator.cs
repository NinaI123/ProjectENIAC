using UnityEngine;
using System.Text;

public class Accumulator : MonoBehaviour
{
    [Header("Digits (index 0 = Most Significant, 9 = Least Significant)")]
    public DigitWheel[] digits = new DigitWheel[10];

    [Header("3D Bulb display (optional)")]
    [Tooltip("Optional: a visual 3D display that shows the numeric value (columns of bulbs)")]
    public AccumulatorDisplay display;

    [Header("Forward chaining (optional)")]
    //public PulseWireController forwardWire;
    public Accumulator nextAccumulator;

    [Header("Selection Highlight")]
    public Color highlightColor = Color.yellow;
    private Renderer[] cachedRenderers;
    private Color[] originalColors;

    void Awake()
    {
        CacheRenderers();
    }

    void CacheRenderers()
    {
        cachedRenderers = GetComponentsInChildren<Renderer>(true);
        if (cachedRenderers != null && cachedRenderers.Length > 0)
        {
            originalColors = new Color[cachedRenderers.Length];
            for (int i = 0; i < cachedRenderers.Length; i++)
            {
                var mat = cachedRenderers[i].material;
                if (mat != null && mat.HasProperty("_Color"))
                    originalColors[i] = mat.color;
                else
                    originalColors[i] = Color.white; // fallback for non-_Color materials (eg TMP)
            }
        }
    }

    /// <summary>
    /// Highlight the accumulator (used by selection UI).
    /// This will only change materials that have a _Color property (avoids TMP errors).
    /// </summary>
    public void Highlight(bool enable)
    {
        if (cachedRenderers == null || cachedRenderers.Length == 0)
            CacheRenderers();

        if (cachedRenderers == null) return;

        for (int i = 0; i < cachedRenderers.Length; i++)
        {
            var rend = cachedRenderers[i];
            if (rend == null) continue;
            var mat = rend.material;
            if (mat == null) continue;
            if (!mat.HasProperty("_Color")) continue;
            mat.color = enable ? highlightColor : originalColors[i];
        }
    }

    /// <summary>
    /// Called by PulseButton / Add code to add one pulse to this accumulator.
    /// </summary>
    public void TriggerPulse()
    {
        Debug.Log($"{name}: pulse received.");
        IncrementDigit(digits.Length - 1); // start at LSD
        UpdateDisplayAndLog();

        // Optionally forward the pulse visually and logically
        //if (forwardWire != null)
            //forwardWire.TriggerPulse();
        if (nextAccumulator != null)
            nextAccumulator.TriggerPulse();
    }

    /// <summary>
    /// Recursive ripple carry starting at index.
    /// </summary>
    void IncrementDigit(int index)
    {
        if (index < 0)
        {
            Debug.Log($"{name}: overflow (carry beyond MSB) - ignored for now.");
            return;
        }

        if (digits == null || index >= digits.Length)
        {
            Debug.LogWarning($"{name}: digits array not correctly configured.");
            return;
        }

        var dw = digits[index];
        if (dw == null)
        {
            Debug.LogWarning($"{name}: Digit at index {index} is not assigned.");
            return;
        }

        int carry = dw.IncrementAndReturnCarry();
        if (carry == 1)
            IncrementDigit(index - 1);
    }

    /// <summary>
    /// Reset all digits to zero.
    /// </summary>
    public void ResetAccumulator()
    {
        if (digits != null)
        {
            for (int i = 0; i < digits.Length; i++)
            {
                if (digits[i] != null) digits[i].ResetDigit();
            }
        }
        UpdateDisplayAndLog();
        Debug.Log($"{name}: reset to 0.");
    }

    /// <summary>
    /// Read the accumulator value as a long (digits[0] is MSD).
    /// </summary>
    public long GetValue()
    {
        long value = 0;
        if (digits == null) return 0;
        for (int i = 0; i < digits.Length; i++)
        {
            int d = (digits[i] != null) ? digits[i].digitValue : 0;
            value = value * 10 + d;
        }
        return value;
    }

    /// <summary>
    /// Write a numeric value into the digit wheels (0..9999999999). Truncates higher digits.
    /// </summary>
    public void SetValue(long value)
    {
        if (value < 0) value = 0;
        // Wrap/truncate to 10 digits (you can change this behavior)
        value = value % 10000000000L;

        if (digits == null) return;

        for (int i = digits.Length - 1; i >= 0; i--)
        {
            int d = (int)(value % 10);
            if (digits[i] != null) digits[i].SetDigit(d);
            value /= 10;
        }
        UpdateDisplayAndLog();
    }

    /// <summary>
    /// Updates visual 3D display (if present) and logs value.
    /// </summary>
    void UpdateDisplayAndLog()
    {
        long v = GetValue();
        if (display != null)
        {
            // Display expects int in the simple implementation; cast safely (clamp if needed)
            if (v > int.MaxValue) v = v % 1000000000; // safe clamp
            display.ShowValue((int)v);
        }
        LogValue();
    }

    void LogValue()
    {
        if (digits == null) return;
        StringBuilder sb = new StringBuilder(digits.Length);
        for (int i = 0; i < digits.Length; i++)
            sb.Append(digits[i] != null ? digits[i].digitValue : 0);
        Debug.Log($"{name} value = {sb}");
    }

    /// <summary>
    /// Helpful debug dump to see internal digits. Call from code when debugging.
    /// </summary>
    public void DebugDump()
    {
        if (digits == null)
        {
            Debug.Log($"{name} dump -> digits array is null");
            return;
        }
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < digits.Length; i++)
        {
            int v = (digits[i] != null) ? digits[i].digitValue : -1;
            sb.Append($"[{i}:{v}] ");
        }
        Debug.Log($"{name} dump -> {sb}");
    }
}
