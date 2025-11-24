using System;
using UnityEngine;

public class EnemySpawner : MonoBehaviour 
{
    private EnemyFactory enemyFactory;
    public Transform spawnTransform;
    private EnemyType enemyToSpawn;

    private void Start()
    {
        enemyFactory = new EnemyFactory();
        InvokeRepeating(nameof(SpawnEnemy), 5, 5);
    }

    private void SpawnEnemy()
    {
         enemyToSpawn = EnumHelpers.GetRandomEnumValue<EnemyType>();
        IEnemy enemy = enemyFactory.GetEnemy(enemyToSpawn);
        if(enemy is MonoBehaviour _ene)
        {
           _ene.transform.position = spawnTransform.position;
            spawnTransform.position += new Vector3(5, 0, -1);
            Camera.main.transform.position += new Vector3(2, 0, -1);
           // enemyToSpawn = EnemyType.Knight;
        }
    }

}

