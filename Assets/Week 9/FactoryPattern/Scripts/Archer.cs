using UnityEngine;

public class Archer : MonoBehaviour,IEnemy
{
    public void Attack()
    {
        Debug.LogWarning("Archer is Attacking !");
    }

    public void Initialize(SO_Enemy enemy)
    {
       // throw new System.NotImplementedException();
    }

    public void ReaciveDamage(int damage)
    {
        Debug.LogWarning("Archer recieved damange !");
    }
}
