using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoadManager : MonoBehaviour
{
    [SerializeField] int _forwardRoad;
    [SerializeField] GameObject[] _roadPrefab;
    [SerializeField] Transform _playerTarget;
    [SerializeField] float _roadLength;

    List<GameObject> _roadLst;

    int _prevRoadindex = -1;
    private void Start()
    {
        _roadLst = new List<GameObject>();

        InitializeRoad();
    }
    private void InitializeRoad()
    {
        for (int i = 0; i < _forwardRoad; i++)
        {
            InstantiateNewRoad(i);
        }
    }
    private void Update()
    {
        int roadIndex = Mathf.FloorToInt(_playerTarget.position.z / _roadLength);
        //Debug.Log("roadIndex : " + roadIndex);

        if (_prevRoadindex != roadIndex)
        {
            InstantiateNewRoad(roadIndex + _forwardRoad);
         
            _prevRoadindex = roadIndex;

            if (_roadLst.Count > _forwardRoad + 2)
                RemoveRoad();
        }
    }

    private void InstantiateNewRoad(int pIndex)
    {
        Debug.Log("instantiate New Road");

        int roadId = Random.Range(0, _roadPrefab.Length);

        GameObject roadGO = Instantiate(_roadPrefab[roadId], transform);
        roadGO.transform.position = new Vector3(0, 0, _roadLength * pIndex);
        _roadLst.Add(roadGO);
    }

    private void RemoveRoad()
    {
        Destroy(_roadLst[0]);

        _roadLst.RemoveAt(0);
    }
}
