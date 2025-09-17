using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Device;
using UnityEngine.SceneManagement;
using static UnityEditor.Experimental.GraphView.GraphView;

public class WinScreen : MonoBehaviour
{
    [SerializeField] private int _winCondition;

    private void Update()
    {
        if (GetComponent<DeathCount>()._count >= _winCondition)
        {
            WinTrigger();
        }
    }
    public void WinTrigger()
    {
            SceneManager.LoadScene(3);
    }
}
