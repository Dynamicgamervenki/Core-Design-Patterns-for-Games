using UnityEngine;

public class Wizard : MonoBehaviour, IEnemy
{
    public void Attack()
    {
        Debug.LogWarning("Wizard is Attacking !");
    }

    public void Initialize(SO_Enemy enemy)
    {
       // throw new System.NotImplementedException();
    }

    public void ReaciveDamage(int damage)
    {
        Debug.LogWarning("Wizard recieved damange !");
    }
}
