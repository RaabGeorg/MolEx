using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class MoleculeSpawner : MonoBehaviour
{
    [SerializeField] ARPlaneManager planes;    // on XR Origin
    [SerializeField] Transform head;           // Main Camera
    [SerializeField] GameObject mockPrefab;
    [SerializeField] float heightAboveTable = 0.25f;

    GameObject current;
    Pose spawnPose;
    Vector3 spawnScale;

    public void SpawnMock() => Spawn(mockPrefab); // for the menu button

    public void Spawn(GameObject prefab)
    {
        if (current) Destroy(current);

        Vector3 pos = TryFindTable(out var table)
            ? table + Vector3.up * heightAboveTable
            : head.position + Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized * 0.6f
                            + Vector3.down * 0.3f; // fallback: in front of the user

        current = Instantiate(prefab, pos, Quaternion.identity);
        spawnPose = new Pose(pos, Quaternion.identity);
        spawnScale = current.transform.localScale;
    }

    public void ResetPose()
    {
        if (!current) return;
        current.transform.SetPositionAndRotation(spawnPose.position, spawnPose.rotation);
        current.transform.localScale = spawnScale;
    }

    // Picks the table closest to the view direction
    bool TryFindTable(out Vector3 center)
    {
        center = default;
        float best = float.MinValue;
        foreach (var p in planes.trackables)
        {
            if (!p.classifications.HasFlag(PlaneClassifications.Table)) continue;
            float score = Vector3.Dot(head.forward, (p.center - head.position).normalized);
            if (score > best) { best = score; center = p.center; }
        }
        return best > float.MinValue;
    }
}
