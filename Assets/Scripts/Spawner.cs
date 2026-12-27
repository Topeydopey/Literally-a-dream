using UnityEngine;

/// <summary>
/// Spawns a prefab at regular intervals at a random height, once the score is high enough.
/// </summary>
public class Spawner : MonoBehaviour
{
    public GameObject prefab; // What to spawn
    public float spawnInterval = 5f; // Interval between spawns
    public Vector2 spawnRangeY = new Vector2(-4f, 4f); // Vertical range for spawning
    public int scoreThreshold = 0; // Score required to start spawning
    public float despawnTime = 15f; // Time before a spawned object is removed

    private void Start()
    {
        InvokeRepeating(nameof(TrySpawn), 0f, spawnInterval);
    }

    private void TrySpawn()
    {
        if (ScoreManager.CurrentScore < scoreThreshold) return;

        float spawnY = Random.Range(spawnRangeY.x, spawnRangeY.y);
        Vector3 spawnPosition = new Vector3(transform.position.x, spawnY, 0f);
        PooledObject.Spawn(prefab, spawnPosition, Quaternion.identity, despawnTime);
    }
}
