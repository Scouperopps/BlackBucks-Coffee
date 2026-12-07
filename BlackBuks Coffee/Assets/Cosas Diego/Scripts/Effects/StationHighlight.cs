using UnityEngine;

public class StationHighlight : MonoBehaviour
{
    private const float MinimumLineWidth = 0.08f;
    private const float MaximumLineWidth = 0.16f;
    private const float HeightOffset = 0.05f;
    private const float OutlinePadding = 0.12f;
    private const float PulseSpeed = 5f;
    private const float MinimumAlpha = 0.55f;

    private static readonly Color HighlightColor = new Color(1f, 0.85f, 0.1f, 1f);

    private LineRenderer _lineRenderer;
    private Material _lineMaterial;

    public static StationHighlight GetOrCreate(GameObject stationObject)
    {
        StationHighlight highlight = stationObject.GetComponent<StationHighlight>();

        if (highlight == null)
        {
            highlight = stationObject.AddComponent<StationHighlight>();
        }

        return highlight;
    }

    private void Awake()
    {
        CreateLineRenderer();
        BuildOutline();
        SetHighlighted(false);
    }

    private void OnDestroy()
    {
        if (_lineMaterial != null)
        {
            Destroy(_lineMaterial);
        }
    }

    private void Update()
    {
        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * PulseSpeed);
        float width = Mathf.Lerp(MinimumLineWidth, MaximumLineWidth, pulse);

        Color color = HighlightColor;
        color.a = Mathf.Lerp(MinimumAlpha, 1f, pulse);

        _lineRenderer.startWidth = width;
        _lineRenderer.endWidth = width;
        _lineRenderer.startColor = color;
        _lineRenderer.endColor = color;
    }

    public void SetHighlighted(bool isHighlighted)
    {
        enabled = isHighlighted;

        if (_lineRenderer != null)
        {
            _lineRenderer.enabled = isHighlighted;
        }
    }

    private void CreateLineRenderer()
    {
        GameObject lineObject = new GameObject("StationHighlightOutline");
        lineObject.transform.SetParent(transform, false);

        _lineRenderer = lineObject.AddComponent<LineRenderer>();
        _lineRenderer.useWorldSpace = true;
        _lineRenderer.loop = true;
        _lineRenderer.positionCount = 4;
        _lineRenderer.alignment = LineAlignment.View;
        _lineRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        _lineRenderer.receiveShadows = false;

        Shader lineShader = Shader.Find("Sprites/Default");

        if (lineShader == null)
        {
            lineShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        }

        if (lineShader != null)
        {
            _lineMaterial = new Material(lineShader);
            _lineRenderer.sharedMaterial = _lineMaterial;
        }
    }

    private void BuildOutline()
    {
        Bounds stationBounds = CalculateStationBounds();
        float outlineHeight = stationBounds.center.y + HeightOffset;

        float minimumX = stationBounds.min.x - OutlinePadding;
        float maximumX = stationBounds.max.x + OutlinePadding;
        float minimumZ = stationBounds.min.z - OutlinePadding;
        float maximumZ = stationBounds.max.z + OutlinePadding;

        _lineRenderer.SetPosition(0, new Vector3(minimumX, outlineHeight, minimumZ));
        _lineRenderer.SetPosition(1, new Vector3(minimumX, outlineHeight, maximumZ));
        _lineRenderer.SetPosition(2, new Vector3(maximumX, outlineHeight, maximumZ));
        _lineRenderer.SetPosition(3, new Vector3(maximumX, outlineHeight, minimumZ));
    }

    private Bounds CalculateStationBounds()
    {
        Collider[] colliders = GetComponentsInChildren<Collider>();
        Bounds combinedBounds = new Bounds(transform.position, Vector3.zero);
        bool hasBounds = false;

        foreach (Collider stationCollider in colliders)
        {
            if (stationCollider.isTrigger)
                continue;

            if (!hasBounds)
            {
                combinedBounds = stationCollider.bounds;
                hasBounds = true;
            }
            else
            {
                combinedBounds.Encapsulate(stationCollider.bounds);
            }
        }

        if (!hasBounds && colliders.Length > 0)
        {
            combinedBounds = colliders[0].bounds;
        }

        return combinedBounds;
    }
}
