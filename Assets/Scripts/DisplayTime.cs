using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class DisplayTime : MonoBehaviour
{
    private TextMesh display;
    void Awake()
    {
        display = GetComponent<TextMesh>();
    }

    void Update()
    {
        display.text = PlayerManager.instance.timeBoxHold.ToString("#.0");
    }
}
