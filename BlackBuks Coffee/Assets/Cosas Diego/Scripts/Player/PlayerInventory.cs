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

    public IReadOnlyList<SphereColor> CarriedSpheres => _carriedSpheres;

    public bool HasAnySphere() => _carriedSpheres.Count > 0;

    public bool IsInventoryFull() => _carriedSpheres.Count >= _maxCapacity;

    public bool TryAddSphere(SphereColor color)
    {
        if (IsInventoryFull())
        {
            Debug.Log("Inventory full. You cannot carry more spheres.");
            return false;
        }

        _carriedSpheres.Add(color);
        CreateSphereVisual(color);

        Debug.Log($"Picked up a {color} sphere. Carrying ({_carriedSpheres.Count}/{_maxCapacity})");

        return true;
    }

    public bool TryRemoveSphere(SphereColor color)
    {
        int sphereIndex = _carriedSpheres.IndexOf(color);

        if (sphereIndex < 0)
            return false;

        _carriedSpheres.RemoveAt(sphereIndex);

        DestroySphereVisualAt(sphereIndex);
        RealignSphereVisuals();

        Debug.Log($"Delivered the {color} sphere.");

        return true;
    }

    public void RemoveAllSpheres()
    {
        if (_carriedSpheres.Count == 0)
            return;

        _carriedSpheres.Clear();

        foreach (GameObject visual in _sphereVisuals)
        {
            if (visual != null)
            {
                Destroy(visual);
            }
        }

        _sphereVisuals.Clear();

        Debug.Log("Dropped all spheres.");
    }

    private void CreateSphereVisual(SphereColor color)
    {
        GameObject prefab = GetSpherePrefab(color);

        if (prefab == null || _sphereHolder == null)
            return;

        GameObject visual = Instantiate(prefab, _sphereHolder);

        visual.transform.localPosition = Vector3.up * (_sphereVisuals.Count * _stackOffset);
        visual.transform.localRotation = Quaternion.identity;

        _sphereVisuals.Add(visual);
    }

    private void DestroySphereVisualAt(int visualIndex)
    {
        if (visualIndex < 0 || visualIndex >= _sphereVisuals.Count)
            return;

        Destroy(_sphereVisuals[visualIndex]);
        _sphereVisuals.RemoveAt(visualIndex);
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
