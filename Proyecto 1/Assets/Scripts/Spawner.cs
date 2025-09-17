using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject[] _spawned;
    [SerializeField] private float _spawnCooldown;
    [SerializeField] private float _spawnStart;
    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("Spawnear", _spawnStart, _spawnCooldown);
    }

    void Spawnear()
    {
        int random = Random.Range(0, 3);

        Instantiate(_spawned[random], transform.position, transform.rotation);
    }
}
