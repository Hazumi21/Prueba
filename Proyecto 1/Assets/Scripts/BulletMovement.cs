using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletMovement : MonoBehaviour
{
    private Rigidbody rb;
    [SerializeField] private float bulletSpeed;
    [SerializeField] private int bulletDamage = 20;


    private EnemyHealth enemyHealth;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        rb.velocity =  transform.forward * bulletSpeed;
        Destroy(gameObject, 2f);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Enemies")
        {
            enemyHealth = collision.gameObject.GetComponent<EnemyHealth>();

            enemyHealth.TakeDamage(bulletDamage);
        }

        Destroy(gameObject);
    }
}
