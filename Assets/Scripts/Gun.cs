using UnityEngine;

public class Gun : MonoBehaviour
{
    [SerializeField] private Bullet _bulletPrefab;

    public void Shoot()
    {
        Instantiate(_bulletPrefab, transform.position, transform.rotation);
    }
}
