using NUnit.Framework.Interfaces;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyData : MonoBehaviour
{
    public static EnemyData Instance { get; private set; }
    public List<SO_Enemy> enemys;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        enemys = new List<SO_Enemy>();
        SO_Enemy[] allEnemys = Resources.LoadAll<SO_Enemy>("EnemyData");
        foreach (SO_Enemy _enemy in allEnemys)
        {
            enemys.Add(_enemy);
        }
    }

    public GameObject GetEnemyBasedOnType(EnemyType type)
    {
        foreach (SO_Enemy _enemy in enemys)
        {
            if (_enemy.enemyType == type)
                return _enemy.enemyPrefab;
        }
        return null;
    }

    public SO_Enemy Get_SO_Enemy(EnemyType type)
    {
        foreach(SO_Enemy _emy in enemys)
        {
            if(_emy.enemyType == type)
                return _emy;
        }
        return null;
    }

}
