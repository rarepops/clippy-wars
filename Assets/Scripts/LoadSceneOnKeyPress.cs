using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSceneOnKeyPress : MonoBehaviour
{
    public string levelToLoad;
    public float delay = 3;

    void Update()
    {
        if (delay >= 0)
        {
            delay -= Time.deltaTime;
        }
        else if (Input.anyKeyDown)
        {
            SceneManager.LoadScene(levelToLoad, LoadSceneMode.Single);
        }
    }
}
