using UnityEngine;

public class Turret : MonoBehaviour
{
    #region private 
    [SerializeField] private Transform spawnTransform;
    [SerializeField] private GameObject bullet;
    [SerializeField] private float invokeTym = 2f;
    [SerializeField] private ParticleSystem sparkle;
    #endregion

    private void Start()
    {
        InvokeRepeating(nameof(Shoot),invokeTym, invokeTym);
        sparkle.Play();
    }

    private void Shoot()
    {
        GameObject bullet = ObjectPool.Instance.GetPooledObject();
        bullet.transform.position = spawnTransform.position;
        bullet.SetActive(true);
    }
}
