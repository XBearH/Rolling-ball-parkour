using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] obstaclePrefabs;
    [SerializeField] private float spawnRate = 2f;
    [SerializeField] private float spawnDistance = 20f;
    [SerializeField] private float spawnWidth = 4f;
    [SerializeField] private Transform player;

    private float lastSpawnZ = 0f;

    private void Start()
    {
        // 初始化生成一些障碍物
        for (int i = 0; i < 10; i++)
        {
            SpawnObstacle();
        }
    }

    private void Update()
    {
        // 持续生成障碍物
        if (player.position.z > lastSpawnZ - spawnDistance)
        {
            SpawnObstacle();
        }
    }

    private void SpawnObstacle()
    {
        lastSpawnZ += spawnDistance;

        // 随机选择障碍物预制体
        GameObject obstaclePrefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];

        // 随机位置
        float randomX = Random.Range(-spawnWidth / 2, spawnWidth / 2);
        Vector3 spawnPosition = new Vector3(randomX, 0.5f, lastSpawnZ);

        // 生成障碍物
        Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity);
    }
}