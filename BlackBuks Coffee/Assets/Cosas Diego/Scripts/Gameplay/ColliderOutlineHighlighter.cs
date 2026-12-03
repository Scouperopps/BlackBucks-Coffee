using UnityEngine;

[RequireComponent(typeof(BoxCollider), typeof(LineRenderer))]
public class ColliderOutlineHighlighter : MonoBehaviour
{
    [Header("Colores")]
    [SerializeField] private Color _idleColor = new Color(1f, 1f, 1f, 0.35f);
    [SerializeField] private Color _activeColor = new Color(1f, 0.85f, 0.1f, 1f);

    [Header("Ajustes Visuales y Detección")]
    [SerializeField] private float _lineWidth = 0.08f;
    [SerializeField] private float _heightOffset = 0.05f;
    [SerializeField] private float _detectionMargin = 0.25f;
    [SerializeField] private bool _alwaysVisible = false;

    private BoxCollider _baseCollider;
    private LineRenderer _lineRenderer;
    private int _playersInside;

    private void Awake()
    {
        _baseCollider = GetComponent<BoxCollider>();
        _lineRenderer = GetComponent<LineRenderer>();

        SetupDetectionTrigger();
        ConfigureLineRenderer();
        BuildBoxOutlinePoints();
        UpdateVisualState();
    }

    private void SetupDetectionTrigger()
    {
        // Si el collider original es sólido, crea un segundo BoxCollider Trigger apenas más grande
        if (!_baseCollider.isTrigger)
        {
            BoxCollider triggerCol = gameObject.AddComponent<BoxCollider>();
            triggerCol.isTrigger = true;
            triggerCol.center = _baseCollider.center;
            triggerCol.size = _baseCollider.size + new Vector3(_detectionMargin * 2f, 0.2f, _detectionMargin * 2f);
        }

        // Asegura que Unity detecte el contacto con el CharacterController del Player
        if (GetComponent<Rigidbody>() == null)
        {
            Rigidbody rb = gameObject.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    private void ConfigureLineRenderer()
    {
        _lineRenderer.useWorldSpace = true;
        _lineRenderer.loop = true;
        _lineRenderer.positionCount = 4;
        _lineRenderer.startWidth = _lineWidth;
        _lineRenderer.endWidth = _lineWidth;
        _lineRenderer.alignment = LineAlignment.View;
        _lineRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        _lineRenderer.receiveShadows = false;

        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null)
            shader = Shader.Find("Sprites/Default");

        if (shader != null)
        {
            _lineRenderer.material = new Material(shader);
        }
    }

    private void BuildBoxOutlinePoints()
    {
        Bounds b = _baseCollider.bounds;
        float y = b.center.y + _heightOffset;

        _lineRenderer.SetPosition(0, new Vector3(b.min.x, y, b.min.z));
        _lineRenderer.SetPosition(1, new Vector3(b.min.x, y, b.max.z));
        _lineRenderer.SetPosition(2, new Vector3(b.max.x, y, b.max.z));
        _lineRenderer.SetPosition(3, new Vector3(b.max.x, y, b.min.z));
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsPlayer(other))
            return;

        _playersInside++;
        UpdateVisualState();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!IsPlayer(other))
            return;

        _playersInside = Mathf.Max(0, _playersInside - 1);
        UpdateVisualState();
    }

    private void UpdateVisualState()
    {
        bool isTouched = _playersInside > 0;
        _lineRenderer.enabled = _alwaysVisible || isTouched;

        Color targetColor = isTouched ? _activeColor : _idleColor;
        _lineRenderer.startColor = targetColor;
        _lineRenderer.endColor = targetColor;
    }

    private bool IsPlayer(Collider other)
    {
        return other.CompareTag("Player") || other.GetComponentInParent<PlayerMovement>() != null;
    }
}