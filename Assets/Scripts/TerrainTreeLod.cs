using UnityEngine;

/// <summary>
/// Reduces how far terrain trees are drawn. Unity does not save
/// Terrain.treeLODBiasMultiplier in the scene, so it is applied at startup.
/// </summary>
public class TerrainTreeLod : MonoBehaviour
{
    [SerializeField, Range(0.1f, 1f), Tooltip("1 = full distance. Lower values hide distant trees sooner.")]
    private float treeLodBias = 0.4f;

    private void Start()
    {
        foreach (Terrain terrain in Terrain.activeTerrains)
            terrain.treeLODBiasMultiplier = treeLodBias;
    }
}
