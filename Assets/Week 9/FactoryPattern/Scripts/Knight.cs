using UnityEngine;

public class Knight : MonoBehaviour, IEnemy
{
    public void Attack()
    {
        Debug.LogWarning("Knight is Attacking !");
    }

    public void Initialize(SO_Enemy enemy)
    {
       // throw new System.NotImplementedException();
    }

    public void ReaciveDamage(int damage)
    {
        Debug.LogWarning("Knight recieved damange !");
    }
}
