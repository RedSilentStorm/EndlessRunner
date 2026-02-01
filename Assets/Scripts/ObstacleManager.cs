using System.Collections.Generic;
using UnityEngine;

public class ObstacleManager : MonoBehaviour
{
    [System.Serializable]
    public class ObstacleLane
    {
        public GameObject[] obstacleVariants;
    }

    public ObstacleLane[] lanes;

    void Start()
    {
        foreach (var lane in lanes)
        {
            foreach (var variant in lane.obstacleVariants)
            {
                variant.SetActive(false);
            }
        }

        List<int> availableLaneIndices = new List<int>();
        for (int i = 0; i < lanes.Length; i++)
        {
            availableLaneIndices.Add(i);
        }

        int randomCount = Random.Range(1, lanes.Length + 1);

        for (int i = 0; i < randomCount; i++)
        {
            int randomIndex = Random.Range(0, availableLaneIndices.Count);
            int selectedLaneIndex = availableLaneIndices[randomIndex];

            var currentLane = lanes[selectedLaneIndex];
            int randomVariantIndex = Random.Range(0, currentLane.obstacleVariants.Length);

            currentLane.obstacleVariants[randomVariantIndex].SetActive(true);

            availableLaneIndices.RemoveAt(randomIndex);
        }
    }
}