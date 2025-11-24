public interface IEnemyFactory
{
    IEnemy GetEnemy(EnemyType enemy);
}

public interface IEnemy
{
    //public void Initialize(SO_Enemy enemy);
    public void Initialize(SO_Enemy enemy);
    void Attack();
    void ReaciveDamage(int damage);
}

