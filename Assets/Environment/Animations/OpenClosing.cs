using System.Security.AccessControl;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading;

public class OpenClosing : MonoBehaviour
{
    private Animator animator;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter(Collider other)
    {
        animator.SetBool("Opening", true);
    }

    private void OnTriggerExit(Collider other)
    {
        animator.SetBool("Opening", false);
    }
}
