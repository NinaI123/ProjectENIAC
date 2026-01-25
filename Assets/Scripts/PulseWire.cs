using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PulseWire : MonoBehaviour
{
    public Transform startPoint;
    public Transform endPoint;
    public LineRenderer lineRenderer;
    public GameObject sparkPrefab;
    public float sparkSpeed = 5f;
    public Color glowColor = Color.cyan;
    public float glowDuration = 0.4f;

    private Material wireMaterial;
    private Color originalEmission;

    void Start()
    {
        if (lineRenderer == null)
            lineRenderer = GetComponent<LineRenderer>();

        wireMaterial = lineRenderer.material;
        originalEmission = wireMaterial.GetColor("_EmissionColor");
        UpdateLinePositions();
    }

    void UpdateLinePositions()
    {
        if (lineRenderer != null)
        {
            lineRenderer.positionCount = 2;
            lineRenderer.SetPosition(0, startPoint.position);
            lineRenderer.SetPosition(1, endPoint.position);
        }
    }

    public void TriggerPulse()
    {
        StartCoroutine(GlowWire());
        StartCoroutine(MoveSpark());
    }

    IEnumerator GlowWire()
    {
        float elapsed = 0f;
        while (elapsed < glowDuration)
        {
            float t = Mathf.PingPong(elapsed * 4f, 1f);
            wireMaterial.SetColor("_EmissionColor", Color.Lerp(originalEmission, glowColor, t));
            elapsed += Time.deltaTime;
            yield return null;
        }
        wireMaterial.SetColor("_EmissionColor", originalEmission);
    }

    IEnumerator MoveSpark()
    {
        GameObject spark = Instantiate(sparkPrefab, startPoint.position, Quaternion.identity);
        float travelTime = Vector3.Distance(startPoint.position, endPoint.position) / sparkSpeed;
        float elapsed = 0f;

        while (elapsed < travelTime)
        {
            float t = elapsed / travelTime;
            spark.transform.position = Vector3.Lerp(startPoint.position, endPoint.position, t);
            elapsed += Time.deltaTime;
            yield return null;
        }
        spark.transform.position = endPoint.position;
        Destroy(spark);
    }
}

//using UnityEngine;

//public class PulseWire : MonoBehaviour
//{
//    public Transform startPoint; // Pulse Button
//    public Transform endPoint;   // Accumulator
//    private LineRenderer lineRenderer;

//    void Start()
//    {
//        lineRenderer = GetComponent<LineRenderer>();
//        lineRenderer.positionCount = 2;
//        lineRenderer.SetPosition(0, startPoint.position);
//        lineRenderer.SetPosition(1, endPoint.position);
//    }
//}

