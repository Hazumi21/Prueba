using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathCount : MonoBehaviour
{
    public int _count = 0;

    public void DeadEnemies()
    {
        _count++;
    }
}
