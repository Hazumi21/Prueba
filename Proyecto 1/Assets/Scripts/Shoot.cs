using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Shoot : MonoBehaviour
{
    [SerializeField] private Transform _bulletSpawner;

    [SerializeField] private GameObject _bullet;

    private AudioSource audioSource;

    private float _coolDown = 0.2f;
    private float _coolDownTimer;

    // Start is called before the first frame update
    void Awake()
    {
        var aSource = GetComponents<AudioSource>();
        audioSource = aSource[0];
    }


    // Update is called once per frame
    void Update()
    {
        _coolDownTimer += Time.deltaTime;

        if (GetComponent<PlayerHealth>().Health > 0)
        {
            if (Input.GetButton("Fire1") && _coolDownTimer > _coolDown)
            {
                Shoot();
            }
        }

        void Shoot()
        {
            _coolDownTimer = 0;
            Instantiate(_bullet, _bulletSpawner.position, _bulletSpawner.rotation);
            audioSource.Play();
        }
    }
}
