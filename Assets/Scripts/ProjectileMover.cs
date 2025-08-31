using UnityEngine;

public class ProjectileMover : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private ParticleSystem _hitPrefab;

    private void Update()
    {
        transform.Translate(transform.up * _speed * Time.deltaTime, Space.World);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        _speed = 0;

        Vector3 contactPointPosition = collision.contacts[0].point;

        var hitVFX = Instantiate(_hitPrefab, contactPointPosition, transform.rotation);
        Destroy(hitVFX.gameObject, hitVFX.main.duration);
        Destroy(gameObject);
    }
}