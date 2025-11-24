using Unity.VisualScripting;
using UnityEngine;

public class EnemyFactory : IEnemyFactory
{
    public IEnemy GetEnemy(EnemyType enemy)
    {
        GameObject newEnemy = GameObject.Instantiate(EnemyData.Instance.GetEnemyBasedOnType(enemy));
        SO_Enemy _newSo = EnemyData.Instance.Get_SO_Enemy(enemy);
        if (newEnemy.TryGetComponent<IEnemy>(out IEnemy ienemy))
        {
            ienemy.Initialize(_newSo);
            return ienemy;
        }
        return null;
            
    }
}
