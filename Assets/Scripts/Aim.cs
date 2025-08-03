using System.Reflection;
using System.Globalization;
using System;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using StarterAssets;
using Cinemachine;
using Unity.VisualScripting;
using Inworld;

public class Aim : MonoBehaviour
{
    
    [SerializeField] private CinemachineVirtualCamera aimCamera;
    [SerializeField] private float nS;
    [SerializeField] private float aS;
    [SerializeField] private LayerMask aimColliderLayerMask = new LayerMask();
    [SerializeField] private Transform debugTransform;
    [SerializeField] private Transform gate;
    [SerializeField] private Transform outDoor;
    [SerializeField] private Transform inDoor;
    [SerializeField] private float maxRaycastDistance = 10f;
    [SerializeField] private LayerMask characterLayer;

    private ThirdPersonController tps;
    
    private StarterAssetsInputs sAI;

    private Animator animator;
    private Animator door;
    private CharacterHandler characterHandler;
    // Start is called before the first frame update
    private void Awake()
    {

        sAI = GetComponent<StarterAssetsInputs>();
        tps = GetComponent<ThirdPersonController>();
        animator = GetComponent<Animator>();
        door = gate.GetComponent<Animator>();
        characterHandler = CharacterHandler.Instance;
    }

    // Update is called once per frame
    private void Update()
    {
        if (sAI.Aim)
        {
            aimCamera.gameObject.SetActive(true);          
            tps.SetSensitivity(aS);

        }
        else
        {
            aimCamera.gameObject.SetActive(false);
            tps.SetSensitivity(nS);
        }


        
        Vector2 SceP = new Vector2(Screen.width/2f, Screen.height/2f);
        Ray ray = Camera.main.ScreenPointToRay(SceP);
        Transform hitTransform = null;
        if (Physics.Raycast(ray, out RaycastHit raycastHit, 999f, aimColliderLayerMask))
        {
            debugTransform.position = raycastHit.point;
            hitTransform = raycastHit.transform;
            
            
        }

        if(sAI.Shoot)
        {
            if(hitTransform != null)
            {
                if(hitTransform.GetComponent<Collider>().GetComponent<InworldCharacter>() != null)
                {
                    InworldCharacter hitCharacter = hitTransform.GetComponent<Collider>().GetComponent<InworldCharacter>();
                    if (hitCharacter && hitCharacter != characterHandler.CurrentCharacter)
                    {
                        // Update current character
                        characterHandler.CurrentCharacter = hitCharacter;
                    }
                }
               if(hitTransform.GetComponent<Door>() != null)
                {
                    //door.SetBool("Out", true);
                    Debug.Log("Door Open");
                    outDoor.position = new Vector3(outDoor.position.x, 20.0f, outDoor.position.z);
                    inDoor.position = new Vector3(inDoor.position.x, 20.0f, inDoor.position.z);
                    //door.Play
                }
                 
                /*if(hitTransform.GetComponent<DoorIn>() != null)
                {
                    //door.SetBool("In", true);
                    Debug.Log("Door Open");
                    inDoor.position = new Vector3(inDoor.position.x, 20.0f, inDoor.position.z);
                    outDoor.position = new Vector3(outDoor.position.x, 20.0f, outDoor.position.z);
                }*/
                if(hitTransform.GetComponent<BulletTarget>() != null)
                {
                    Debug.Log("Shoot Target");
                }
                else
                {
                    Debug.Log("Shoot Something Else");
                }
            }

            sAI.Shoot = false;
        }
    }
}
