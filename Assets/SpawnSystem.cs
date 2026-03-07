using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnSystem : MonoBehaviour
{
    public Transform[] spawnPoints;
    public GameObject Enemy;
    int randomSpawnPoint;
    // Start is called before the first frame update
    void Start()
    {
       InvokeRepeating("SpawnEnemy", 0, 1.5f);
    }
    void SpawnEnemy()
    {
        randomSpawnPoint = Random.Range(0, spawnPoints.Length);
        Instantiate(Enemy, spawnPoints[randomSpawnPoint].position, Quaternion.identity);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
