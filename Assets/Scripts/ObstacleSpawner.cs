using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public float spawnZStart = 20f;
    public float xLimit = 4f;
    public float yPos = 0.5f;
    public Transform player;

    public float minSpacing = 6f;   // minimum distance between obstacles
    public float maxSpacing = 10f;  // maximum distance between obstacles
    public float safeXDistance = 1.5f; // to prevent overlapping horizontally - optional

    private float nextSpawnZ;
    private float lastXPos = 0f;

    void Start()
    {
        nextSpawnZ = spawnZStart;
    }

    void Update()
    {
        while (nextSpawnZ < player.position.z + 50f)
        {
            SpawnObstacle(nextSpawnZ);
            nextSpawnZ += Random.Range(minSpacing, maxSpacing);
        }
    }

    void SpawnObstacle(float zPos)
    {
        float xPos;

        // ensure obstacles aren't too close on x-axis to the previous one
        do
        {
            xPos = Random.Range(-xLimit, xLimit);
        }
        while (Mathf.Abs(xPos - lastXPos) < safeXDistance);

        lastXPos = xPos;

        Vector3 spawnPos = new Vector3(xPos, yPos, zPos);
        Instantiate(obstaclePrefab, spawnPos, Quaternion.identity);
    }
}
