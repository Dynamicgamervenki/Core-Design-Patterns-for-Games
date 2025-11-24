using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float lifeSpan = 3.0f;
    [SerializeField] private float projectileSpeed = 5.0f;
    bool canMove = false;

    //private void Start()
    //{
    //    Invoke(nameof(SetLifeSpan), lifeSpan);
    //}

    private void Update()
    {
        if (!canMove) return;
        Move();
    }

    private void Move()
    {
        transform.Translate(Vector3.forward * projectileSpeed * Time.deltaTime);
    }

    private void SetLifeSpan()
    {
        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        Invoke(nameof(SetLifeSpan), lifeSpan);
        canMove = true;
    }

    private void OnDisable()
    {
        canMove = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Target"))
        {
            transform.position = Vector3.zero;
            SetLifeSpan();

        }
    }

}
