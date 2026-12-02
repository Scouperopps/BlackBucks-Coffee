using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class PlayerInventory : MonoBehaviour
{
    [FormerlySerializedAs("maxCapacity")]
    [SerializeField] private int _maxCapacity = 3;
    [FormerlySerializedAs("stackOffset")]
    [SerializeField] private float _stackOffset = 0.4f;
    [FormerlySerializedAs("sphereHolder")]
    [SerializeField] private Transform _sphereHolder;
    [FormerlySerializedAs("redSpherePrefab")]
    [SerializeField] private GameObject _redSpherePrefab;
    [FormerlySerializedAs("blueSpherePrefab")]
    [SerializeField] private GameObject _blueSpherePrefab;
    [FormerlySerializedAs("greenSpherePrefab")]
    [SerializeField] private GameObject _greenSpherePrefab;

    private readonly List<SphereColor> _carriedSpheres = new List<SphereColor>();
    private readonly List<GameObject> _sphereVisuals = new List<GameObject>();
    private readonly Stack<GameObject>[] _visualPools = CreateVisualPools();

    private static Stack<GameObject>[] CreateVisualPools()
    {
        Stack<GameObject>[] pools = new Stack<GameObject>[Enum.GetValues(typeof(SphereColor)).Length];

        for (int i = 0; i < pools.Length; i++)
        {
            pools[i] = new Stack<GameObject>(4);
        }

        return pools;
    }

    public IReadOnlyList<SphereColor> CarriedSpheres => _carriedSpheres;

    public bool HasAnySphere() => _carriedSpheres.Count > 0;

    public bool IsInventoryFull() => _carriedSpheres.Count >= _maxCapacity;

    public bool TryAddSphere(SphereColor color)
    {
        if (IsInventoryFull())
        {
            GameLog.Info("Inventory full. You cannot carry more spheres.");
            return false;
        }

        _carriedSpheres.Add(color);
        CreateSphereVisual(color);

        GameLog.Info($"Picked up a {color} sphere. Carrying ({_carriedSpheres.Count}/{_maxCapacity})");

        return true;
    }

    public bool TryRemoveSphere(SphereColor color)
    {
        int sphereIndex = _carriedSpheres.IndexOf(color);

        if (sphereIndex < 0)
            return false;

        _carriedSpheres.RemoveAt(sphereIndex);

        ReleaseSphereVisualAt(sphereIndex, color);
        RealignSphereVisuals();

        GameLog.Info($"Delivered the {color} sphere.");

        return true;
    }

    public void RemoveAllSpheres()
    {
        if (_carriedSpheres.Count == 0)
            return;

        for (int i = _sphereVisuals.Count - 1; i >= 0; i--)
        {
            ReleaseSphereVisualAt(i, _carriedSpheres[i]);
        }

        _carriedSpheres.Clear();

        GameLog.Info("Dropped all spheres.");
    }

    private void CreateSphereVisual(SphereColor color)
    {
        if (_sphereHolder == null)
            return;

        GameObject visual = AcquireSphereVisual(color);

        if (visual == null)
            return;

        visual.transform.localPosition = Vector3.up * (_sphereVisuals.Count * _stackOffset);
        visual.transform.localRotation = Quaternion.identity;

        _sphereVisuals.Add(visual);
    }

    private GameObject AcquireSphereVisual(SphereColor color)
    {
        Stack<GameObject> pool = _visualPools[(int)color];

        if (pool.Count > 0)
        {
            GameObject pooledVisual = pool.Pop();
            pooledVisual.SetActive(true);
            return pooledVisual;
        }

        GameObject prefab = GetSpherePrefab(color);
        return prefab != null ? Instantiate(prefab, _sphereHolder) : null;
    }

    private void ReleaseSphereVisualAt(int visualIndex, SphereColor color)
    {
        if (visualIndex < 0 || visualIndex >= _sphereVisuals.Count)
            return;

        GameObject visual = _sphereVisuals[visualIndex];
        _sphereVisuals.RemoveAt(visualIndex);

        if (visual == null)
            return;

        visual.SetActive(false);
        _visualPools[(int)color].Push(visual);
    }

    private void RealignSphereVisuals()
    {
        for (int i = 0; i < _sphereVisuals.Count; i++)
        {
            if (_sphereVisuals[i] != null)
            {
                _sphereVisuals[i].transform.localPosition = Vector3.up * (i * _stackOffset);
            }
        }
    }

    private GameObject GetSpherePrefab(SphereColor color)
    {
        switch (color)
        {
            case SphereColor.Red:
                return _redSpherePrefab;
            case SphereColor.Blue:
                return _blueSpherePrefab;
            case SphereColor.Green:
                return _greenSpherePrefab;
            default:
                return null;
        }
    }
}
