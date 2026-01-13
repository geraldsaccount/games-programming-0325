using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject _prefab;
    [SerializeField] private float _radius;
    [SerializeField] private int _count;



    void Start()
    {
        Spawn();
    }
    public List<GameObject> Spawn()
    {
        List<GameObject> spawnedObjects = new();
        for (int i = 0; i < _count; i++)
        {
            Vector3 pos = Random.insideUnitCircle * _radius;
            GameObject spawnedObject = Instantiate(_prefab, pos, Quaternion.identity);
            spawnedObject.name = $"{_prefab.name}_{i + 1}";
            spawnedObjects.Add(spawnedObject);
        }

        return spawnedObjects;
    }

    public void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _radius);
    }
}