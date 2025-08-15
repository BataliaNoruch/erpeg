using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using TMPro;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public Camera firstPersonCamera;
    public Camera thirdPersonCamera;
    public AudioListener fpcAudioListener;
    public AudioListener tpcAudioListener;

    public GameObject PlayerMesh;

    public Collider PlayerCollider;

    public GameObject hairRenderer;

    public int hp = 100;
    public int stamina = 100;
    public int mana = 0;

    public float fireCooldown = 0.8f;
    private float nextFireTime = 0f;
    public HitController hitController;

    public Animator animator;
    public GameObject player;

    public float interactionTime = 0f;
    public float nextInteractionTime = 10f;
     //public TextMeshProUGUI manaText;
    public ManaInteraction manaInteraction;
    public HPInteraction hpInteraction;

   

    // Start is called before the first frame update
    void Start()
    {
        firstPersonCamera.enabled = true;
        fpcAudioListener.enabled = true;

        thirdPersonCamera.enabled = false;
        tpcAudioListener.enabled = false;

        PlayerMesh.SetActive(false);
        PlayerCollider.enabled = true;
        hairRenderer.SetActive(false);



    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            ChangeCamera();
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            hp = hp - 20;

        }

        if (Input.GetButton("Fire1") && Time.time >= nextFireTime)
        {
            hitController.Shoot();
            nextFireTime = Time.time + fireCooldown;

        }

        if (Input.GetKeyDown(KeyCode.E) && Time.time >= interactionTime)
        {
            hitController.Interact();
            interactionTime = Time.time + nextInteractionTime;
            manaInteraction.manaText.enabled = false;
            hpInteraction.hpText.enabled = false;

        }

        if (Input.GetButtonDown("Fire2"))
        {
            hitController.InteractFood();
        }

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D))
        {
            var playANIM = player.GetComponent<Animator>();
            playANIM.Play("walk");


        }
        else
        {
            var playANIM = player.GetComponent<Animator>();
            playANIM.Play("idle");
        }

       
    }
    
    public void Interact()
    {
        
    }

    private void ChangeCamera()
    {
        if (firstPersonCamera.enabled == true)
        {
            firstPersonCamera.enabled = false;
            fpcAudioListener.enabled = false;

            thirdPersonCamera.enabled = true;
            tpcAudioListener.enabled = true;

            PlayerMesh.SetActive(true);
            PlayerCollider.enabled = false;
            hairRenderer.SetActive(true);
        }
        else if (firstPersonCamera.enabled == false)
        {
            firstPersonCamera.enabled = true;
            fpcAudioListener.enabled = true;

            thirdPersonCamera.enabled = false;
            tpcAudioListener.enabled = false;

            PlayerMesh.SetActive(false);
            PlayerCollider.enabled = true;
            hairRenderer.SetActive(false);
        }

    }

    
}
