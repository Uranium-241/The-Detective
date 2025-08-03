using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChatMovementDisparity : MonoBehaviour
{
    [SerializeField] GameObject canvas;
    [SerializeField] GameObject player;
    //[SerializeField] private Aim aim;
    // Update is called once per frame
    void Update()
    {
        if(canvas.activeSelf)
        {
            player.GetComponent<CharacterController>().enabled = false;
            player.GetComponent<Aim>().enabled = false;
        }
        else
        {
            player.GetComponent<CharacterController>().enabled = true;
            player.GetComponent<Aim>().enabled = true;
        }
    }
}
