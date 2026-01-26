
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TerrainManager : MonoBehaviour
{
    [SerializeField] ScoreManager scoreManager;
    [SerializeField] int forwardRoad;
    [SerializeField] GameObject[] roadPrefab;
    [SerializeField] Transform PlayerTarget;
    [SerializeField] float roadlength;

    List<GameObject> roadList;

    int _roadIndex = -1;

    private void Start()
    {
        roadList = new List<GameObject>();

        InitialiseRoad();
    }

    private void InitialiseRoad()
    {
        for (int i = -1; i < forwardRoad; i++)
        {
            InstantiateNewRoad(i);
        }
    }

    private void Update()
    {
        int roadIndex = Mathf.FloorToInt(PlayerTarget.position.z / roadlength);
        //Debug.Log("road Index" + roadIndex);

        if (_roadIndex != roadIndex)
        {
            InstantiateNewRoad(roadIndex + forwardRoad);

            _roadIndex = roadIndex;

            if (roadList.Count > forwardRoad + 2)
                RemoveRoad();
        }
    }

    private void InstantiateNewRoad(int pIndex)
    {
        Debug.Log("New Road");

        int roadId = Random.Range(0, roadPrefab.Length);

        GameObject roadGO = Instantiate(roadPrefab[roadId], transform);
        roadGO.transform.position = new Vector3(0, 0, roadlength * pIndex);
        roadList.Add(roadGO);
        //scoreManager.AddScore(100);
    }
    private void RemoveRoad()
    {
        Destroy(roadList[0]);
        roadList.RemoveAt(0);
    }
    
    
}
