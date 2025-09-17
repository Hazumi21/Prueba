using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] int _health;
    [SerializeField] int _damageTaken;

    [SerializeField] GameObject _gameOverTrigger;

    private Animator _anim;
    private AudioSource audioSource;

    public int Health { get { return _health; } private set { } }

    // Start is called before the first frame update
    void Start()
    {
        _anim = GetComponent<Animator>();
        var aSource = GetComponents<AudioSource>();
        audioSource = aSource[1];
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Enemies")
        {
            _health -= _damageTaken;
            audioSource.Play();
        }

        if (_health <= 0)
        {
            Death();
        }
    }

    void Death()
    {
        GetComponent<Collider>().enabled = false;
        GetComponent<Rigidbody>().useGravity = false;
        _anim.SetBool("IsDead", true);
        Destroy(gameObject, 4f);
        _gameOverTrigger.GetComponent<GameOver>().GameOverTrigger();
    }
}
