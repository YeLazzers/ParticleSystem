using System.Collections;
using UnityEngine;

public class Attacker : MonoBehaviour
{
    [SerializeField] private Gun _gun;
    [SerializeField] private float _attackCD = 0.5f;
    private WaitForSeconds _waiter;

    private void Awake()
    {
        _waiter = new WaitForSeconds(_attackCD);
    }
    private void Start()
    {
        StartCoroutine(Shooting());
    }

    private IEnumerator Shooting()
    {
        while (enabled)
        {
            yield return _waiter;
            _gun.Shoot();
        }
    }
}
