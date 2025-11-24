using UnityEngine;

[CreateAssetMenu(fileName = "SO_Enemy", menuName = "Scriptable Objects/SO_Enemy")]
public class SO_Enemy : ScriptableObject
{
    public EnemyType enemyType;
    public GameObject enemyPrefab;
}

public enum EnemyType
{
    Archer,
    Knight,
    Assassin,
    Wizard
}

