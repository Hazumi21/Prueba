using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LifeHUD : MonoBehaviour
{
    private GameObject _player;

    [SerializeField] TextMeshProUGUI _value;
    // Start is called before the first frame update
    void Start()
    {
        if(GameObject.FindGameObjectWithTag("Player") != null)
        {
            _player = GameObject.FindGameObjectWithTag("Player");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (GameObject.FindGameObjectWithTag("Player") != null)
        {
            _value.text = _player.GetComponent<PlayerHealth>().Health.ToString();
        }
    }
}
