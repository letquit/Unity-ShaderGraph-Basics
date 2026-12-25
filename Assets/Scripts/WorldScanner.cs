using UnityEngine;
using UnityEngine.InputSystem;

public class WorldScanner : MonoBehaviour
{
    [Min(0.01f)] public float scanSpeed = 25f;
    public Terrain terrain;

    private static readonly int ScanOrigin = Shader.PropertyToID("_ScanOrigin");
    private static readonly int ScanDistance = Shader.PropertyToID("_ScanDistance");

    private TerrainCollider terrainCollider;
    private MaterialPropertyBlock properties;
    private MaterialPropertyBlock originalProperties;
    private float scanDistance;
    private float endDistance;

    private void OnEnable()
    {
        if (terrain == null || terrain.terrainData == null || !terrain.TryGetComponent(out terrainCollider))
        {
            Debug.LogError("WorldScanner requires a Terrain with TerrainData and a TerrainCollider.", this);
            enabled = false;
            return;
        }

        // Keep the scan local to this terrain and restore its preview when play stops.
        originalProperties = new MaterialPropertyBlock();
        properties = new MaterialPropertyBlock();
        terrain.GetSplatMaterialPropertyBlock(originalProperties);
        terrain.GetSplatMaterialPropertyBlock(properties);
        endDistance = terrain.terrainData.bounds.size.magnitude;
        SetDistance(endDistance);
    }

    private void OnDisable()
    {
        if (terrain != null && originalProperties != null)
            terrain.SetSplatMaterialPropertyBlock(originalProperties);
    }

    private void Update()
    {
        var mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame && Camera.main is Camera camera)
        {
            Ray ray = camera.ScreenPointToRay(mouse.position.ReadValue());
            if (terrainCollider.Raycast(ray, out RaycastHit hit, camera.farClipPlane))
            {
                properties.SetVector(ScanOrigin, hit.point);
                SetDistance(0f);
                return;
            }
        }

        if (scanDistance < endDistance)
            SetDistance(scanDistance + Time.deltaTime * scanSpeed);
    }

    private void SetDistance(float distance)
    {
        scanDistance = distance;
        properties.SetFloat(ScanDistance, distance);
        terrain.SetSplatMaterialPropertyBlock(properties);
    }
}
