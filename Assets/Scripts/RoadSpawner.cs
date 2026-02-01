using UnityEngine;

public class RoadSpawner : MonoBehaviour
{
    public GameObject emptyRoadPrefab;
    public GameObject obstacleRoadPrefab;

    public Vector3 nextSpawnPoint;
    private int roadCount = 0;

    private void Start()
    {
        for (int i = 0; i < 15; i++)
        {
            SpawnRoad();
        }
    }

    public void SpawnRoad()
    {
        GameObject temp;

        if (roadCount < 1)
        {
            temp = Instantiate(emptyRoadPrefab, nextSpawnPoint, Quaternion.identity);
        }
        else
        {
            temp = Instantiate(obstacleRoadPrefab, nextSpawnPoint, Quaternion.identity);
        }

        roadCount++;
        nextSpawnPoint = temp.transform.Find("NextSpawnPoint").position + new Vector3(0, 0, 10f);
    }
}