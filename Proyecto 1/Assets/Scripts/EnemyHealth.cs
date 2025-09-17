using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] int _health;

    private GameObject HUD;

    private Animator _anim;

    public int Health { get {return _health;} private set { } }

    // Start is called before the first frame update
    void Start()
    {
        _anim = GetComponent<Animator>();
        HUD = GameObject.FindGameObjectWithTag("HUD");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(int damage)
    {
        _health -= damage;

        if(_health <= 0)
        {
            Death();
        }
    }

    void Death()
    {
        gameObject.GetComponent<Collider>().enabled = false;
        _anim.SetBool("IsDead", true);
        Destroy(gameObject, 3f);
        HUD.GetComponent<DeathCount>().DeadEnemies();
    }
}
