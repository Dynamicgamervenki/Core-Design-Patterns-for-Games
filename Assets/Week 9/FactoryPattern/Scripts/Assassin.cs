using UnityEngine;

public class Assassin : MonoBehaviour,IEnemy
{
    public void Attack()
    {
        Debug.LogWarning("Assassin is Attacking !");
    }

    public void Initialize(SO_Enemy enemy)
    {
      //  throw new System.NotImplementedException();
    }

    public void ReaciveDamage(int damage)
    {
        Debug.LogWarning("Assassin recieved damange !");
    }
}
