using UnityEngine;

public class enemyDrop : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject prefabToSpawn;
    [SerializeField] private Vector3 positionOffset = Vector3.zero;
    [SerializeField] private bool matchParentRotation = true;
    [SerializeField] private bool parentToCurrentHierarchy = false;

    private Transform _trackedParent;
    private Vector3 _lastDeathPosition;
    private Quaternion _lastDeathRotation;
    private bool _hasSpawned;
    private bool _isQuitting;

    private void Awake()
    {
        _trackedParent = transform.parent;
        UpdateCachedPose();
    }

    private void LateUpdate()
    {
        UpdateCachedPose();
    }

    private void UpdateCachedPose()
    {
        if (_trackedParent != null)
        {
            _lastDeathPosition = _trackedParent.position;
            _lastDeathRotation = _trackedParent.rotation;
        }
        else
        {
            _lastDeathPosition = transform.position;
            _lastDeathRotation = transform.rotation;
        }
    }

    private void OnApplicationQuit()
    {
        _isQuitting = true;
    }

    private void OnDestroy()
    {
        if (_isQuitting || _hasSpawned || prefabToSpawn == null)
        {
            return;
        }

        if (!gameObject.scene.isLoaded)
        {
            return;
        }

        _hasSpawned = true;

        // Grab latest world transform if still valid, otherwise use cached frame pose
        Vector3 basePosition = _trackedParent != null ? _trackedParent.position : _lastDeathPosition;
        Quaternion baseRotation = _trackedParent != null ? _trackedParent.rotation : _lastDeathRotation;

        Quaternion spawnRotation = matchParentRotation ? baseRotation : Quaternion.identity;
        Vector3 spawnPosition = basePosition + spawnRotation * positionOffset;

        Transform newParent = parentToCurrentHierarchy ? transform.parent : null;
        Instantiate(prefabToSpawn, spawnPosition, spawnRotation, newParent);
    }
}