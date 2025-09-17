using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DeathCountHUD : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI _value;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        _value.text = GetComponent<DeathCount>()._count.ToString();
    }
}
