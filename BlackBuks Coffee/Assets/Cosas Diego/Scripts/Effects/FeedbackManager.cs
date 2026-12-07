using System.Collections.Generic;
using UnityEngine;

public class FeedbackManager : Singleton<FeedbackManager>
{
    private const int PooledBurstCount = 8;
    private const int BurstParticleCount = 18;
    private const float BurstLifetimeSeconds = 0.6f;
    private const float BurstSpeed = 2.4f;
    private const float BurstParticleSize = 0.14f;
    private const float BurstHeightOffset = 0.8f;

    [SerializeField] private Material _particleMaterial;
    [SerializeField] private Color _redSphereColor = new Color(0.95f, 0.25f, 0.25f);
    [SerializeField] private Color _blueSphereColor = new Color(0.25f, 0.5f, 0.95f);
    [SerializeField] private Color _greenSphereColor = new Color(0.3f, 0.85f, 0.35f);
    [SerializeField] private Color _neutralColor = new Color(0.85f, 0.85f, 0.85f);
    [SerializeField] private Color _successColor = new Color(1f, 0.85f, 0.25f);
    [SerializeField] private Color _failureColor = new Color(0.9f, 0.2f, 0.2f);

    private readonly Queue<ParticleSystem> _availableBursts = new Queue<ParticleSystem>();
    private readonly List<ParticleSystem> _allBursts = new List<ParticleSystem>();

    public Color NeutralColor => _neutralColor;
    public Color SuccessColor => _successColor;
    public Color FailureColor => _failureColor;

    protected override void OnSingletonAwake()
    {
        for (int i = 0; i < PooledBurstCount; i++)
        {
            ParticleSystem burst = CreateBurst();
            _allBursts.Add(burst);
            _availableBursts.Enqueue(burst);
        }
    }

    public Color GetSphereColor(SphereColor sphereColor)
    {
        switch (sphereColor)
        {
            case SphereColor.Red:
                return _redSphereColor;
            case SphereColor.Blue:
                return _blueSphereColor;
            case SphereColor.Green:
                return _greenSphereColor;
            default:
                return _neutralColor;
        }
    }

    public void PlayBurst(Vector3 worldPosition, Color color)
    {
        ParticleSystem burst = AcquireBurst();

        if (burst == null)
            return;

        burst.transform.position = worldPosition + Vector3.up * BurstHeightOffset;

        ParticleSystem.MainModule main = burst.main;
        main.startColor = color;

        burst.Clear();
        burst.Play();

        _availableBursts.Enqueue(burst);
    }

    private ParticleSystem AcquireBurst()
    {
        if (_availableBursts.Count == 0)
            return null;

        return _availableBursts.Dequeue();
    }

    private ParticleSystem CreateBurst()
    {
        GameObject burstObject = new GameObject("InteractionBurst");
        burstObject.transform.SetParent(transform, false);

        ParticleSystem burst = burstObject.AddComponent<ParticleSystem>();
        burst.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        ParticleSystem.MainModule main = burst.main;
        main.loop = false;
        main.playOnAwake = false;
        main.duration = BurstLifetimeSeconds;
        main.startLifetime = BurstLifetimeSeconds;
        main.startSpeed = new ParticleSystem.MinMaxCurve(BurstSpeed * 0.5f, BurstSpeed);
        main.startSize = new ParticleSystem.MinMaxCurve(BurstParticleSize * 0.6f, BurstParticleSize);
        main.gravityModifier = 0.8f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = BurstParticleCount * 2;

        ParticleSystem.EmissionModule emission = burst.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)BurstParticleCount) });

        ParticleSystem.ShapeModule shape = burst.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.15f;

        ParticleSystem.ColorOverLifetimeModule colorOverLifetime = burst.colorOverLifetime;
        colorOverLifetime.enabled = true;

        Gradient fadeGradient = new Gradient();
        fadeGradient.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
        colorOverLifetime.color = fadeGradient;

        ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = burst.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.2f));

        ParticleSystemRenderer particleRenderer = burst.GetComponent<ParticleSystemRenderer>();
        particleRenderer.sharedMaterial = ResolveParticleMaterial();

        return burst;
    }

    private Material ResolveParticleMaterial()
    {
        if (_particleMaterial != null)
            return _particleMaterial;

        Shader fallbackShader = Shader.Find("Sprites/Default");

        if (fallbackShader == null)
        {
            fallbackShader = Shader.Find("Particles/Standard Unlit");
        }

        return fallbackShader != null ? new Material(fallbackShader) : null;
    }
}
