using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class NPCFight : MonoBehaviour
{
   
    public PlayerController playerController;
    public Animator animator;
    public Transform playerTransform;
    public TargetController targetController;
    public Transform enemyTransform;
    public Rigidbody enemyRB;
    public GameObject enemy;
    public Collider trigger;
    public GameObject ³om;
    public HumanAnimator humanAnimator;

    public bool attackPlayer = false;
    public float NPCspeed = 1.5f;
    public float rotationSpeed = 600f;
    


    // Start is called before the first frame update
    void Start()
    {
        humanAnimator.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {

        

        if (attackPlayer)
        {
            var objANIM = GetComponent<Animator>();
            objANIM.Play("walk");
            objANIM.Play("crowbar hit");

            Walk();
            //transform.position = Vector3.Lerp(transform.position, playerTransform.position, NPCspeed * Time.deltaTime);

            if (playerTransform == null) return;
            
            // Calculate direction
            Vector3 direction = playerTransform.position - transform.position;
            direction.Normalize();

            transform.Translate(direction * NPCspeed * Time.deltaTime, Space.World);
            direction.y = 0; // Optional: If you only want horizontal rotation
            var rotDirection = new Vector3(direction.z, 0, -direction.x);
            // Calculate rotation
            Quaternion targetRotation = Quaternion.LookRotation(rotDirection);
            
            // Smoothly rotate
            //transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);



            /*Walk();

            var direction = Vector3.Lerp(transform.position, playerTransform.position, speed);
            direction.Normalize();
            //NPCTransform.rotation = Quaternion.Euler(direction);
            enemyTransform.Translate(direction * speed * Time.deltaTime, Space.World);

            /*if (direction != Vector3.zero)
            {
                var rotDirection = new Vector3(direction.z, 0, -direction.x); // direction vector rotated 90 degrees clockwise by negating X and swapping X with Z
                Quaternion toRotation = Quaternion.LookRotation(rotDirection, Vector3.up);
                NPCTransform.rotation = Quaternion.RotateTowards(NPCTransform.rotation, toRotation, RotationSpeed * Time.deltaTime);
            }*/
        }

    }

    
    public void Walk()
    {
        
        var enemyHP = enemy.GetComponent<TargetController>();
        if (enemyHP.targetHP < 1)
        {

            //transform.Translate(new Vector3(0, 0, 0) * Time.deltaTime);
            Destroy(trigger);
            attackPlayer = false;
            Debug.Log("zabite dziecko");
            var objANIM = GetComponent<Animator>();
            
            objANIM.Play("looking around_1");
            ³om.SetActive(false);
            humanAnimator.enabled = true;
            //dialog!!!!!!

            


        }
        else
        {


        }
    }

   
}
