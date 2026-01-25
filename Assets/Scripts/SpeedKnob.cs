using UnityEngine;

public class SpeedKnob : MonoBehaviour
{
    [Header("References")]
    public ClockManager clock;

    [Header("Rotation")]
    public float minAngle = -135f;
    public float maxAngle = 135f;
    public float rotationSensitivity = 0.4f;

    [Header("Clock Speed Mapping")]
    public float minTickInterval = 1.5f; // slow
    public float maxTickInterval = 0.1f; // fast

    float currentAngle;
    bool dragging;

    void Start()
    {
        currentAngle = transform.localEulerAngles.y;
        if (currentAngle > 180f) currentAngle -= 360f;
    }

    void OnMouseDown()
    {
        dragging = true;
    }

    void OnMouseUp()
    {
        dragging = false;
    }

    void OnMouseDrag()
    {
        if (!dragging || clock == null) return;

        float mouseDelta = Input.GetAxis("Mouse X");
        currentAngle += mouseDelta * rotationSensitivity * 100f;
        currentAngle = Mathf.Clamp(currentAngle, minAngle, maxAngle);

        transform.localEulerAngles = new Vector3(0f, currentAngle, 0f);

        UpdateClockSpeed();
    }

    void UpdateClockSpeed()
    {
        float t = Mathf.InverseLerp(minAngle, maxAngle, currentAngle);
        float interval = Mathf.Lerp(minTickInterval, maxTickInterval, t);

        clock.SetSpeed(interval);

        Debug.Log($"Clock speed set -> {interval:0.00}s per tick");
    }
}
