using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Device;
using UnityEngine.SceneManagement;
using static UnityEditor.Experimental.GraphView.GraphView;

public class GameOver : MonoBehaviour
{
    public void GameOverTrigger()
    {
        Invoke("GameOverScreen", 5f);
    }

    public void GameOverScreen()
    {
        SceneManager.LoadScene(2);
    }
}
