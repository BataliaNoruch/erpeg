

using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

public class HumanAnimator : MonoBehaviour
{

    /*public float duration;    //the max time of a walking session (set to ten)
    float elapsedTime = 0f; //time since started walk
    float wait = 0f; //wait this much time
    float waitTime = 0f; //waited this much time8*/
    //public Collider BonkCollider;
    //public GameObject Chibi;
    float randomT;
    float randomX;  //randomly go this X direction
    float randomZ; //randomly go this Z direction
    float randomY;
    float elapsedTime = 0f;
    public Animator animator;
    public Transform NPCTransform;
    public int NPCspeed = 1;
    public float RotationSpeed;
    public Collider PeopleTrigger;

    //start moving
    public TargetController targetController;

    void Start()
    {
        randomT = Random.Range(2, 5);
        randomZ = Random.Range(-30, 30);
        randomX = Random.Range(-30, 30);
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;
        if(elapsedTime >= randomT)
        {
            elapsedTime = 0f;
            randomZ = Random.Range(-30, 30);
            randomX = Random.Range(-30, 30);
        }
        //randomY = Random.Range(-3, 3);
        var objANIM = GetComponent<Animator>();
        objANIM.Play("walk");

        Walk();

        var direction = new Vector3(randomX, 0, randomZ);
        direction.Normalize();
        //NPCTransform.rotation = Quaternion.Euler(direction);
        NPCTransform.Translate(direction * NPCspeed * Time.deltaTime, Space.World);

        if (direction != Vector3.zero)
        {
            var rotDirection = new Vector3(direction.z, 0, -direction.x); // direction vector rotated 90 degrees clockwise by negating X and swapping X with Z
            Quaternion toRotation = Quaternion.LookRotation(rotDirection, Vector3.up);
            NPCTransform.rotation = Quaternion.RotateTowards(NPCTransform.rotation, toRotation, RotationSpeed * Time.deltaTime);
        }

        /*if (PeopleTrigger.isTrigger)
        {
            var rotDirection = new Vector3(180, 0, 0); // direction vector rotated 90 degrees clockwise by negating X and swapping X with Z
            Quaternion toRotation = Quaternion.LookRotation(rotDirection, Vector3.up);
            NPCTransform.rotation = Quaternion.RotateTowards(NPCTransform.rotation, toRotation, RotationSpeed * Time.deltaTime);
        }*/
        //randomX = Random.Range(-5, 5);


        //Debug.Log (elapsedTime);

        //if (elapsedTime < duration && move)

        //if its moving and didn't move too much


        /*if (BonkCollider.isTrigger == true)
        {
            //do not move and start waiting for random 
            //wait = Random.Range(5, 10);
            //waitTime = 0f;
            transform.Rotate(new Vector3(0, randomY, 0) * Time.deltaTime);
        }
        else
        {
            //done waiting. Move to these random directions

            //randomX = Random.Range(-3, 3);
            // randomZ = Random.Range(1, 5);
        }*/


    }
    public void Walk()
    {
        if (targetController.targetHP < 1)
        {

            //transform.Translate(new Vector3(0, 0, 0) * Time.deltaTime);

            Debug.Log("zabite dziecko");
        }
        else
        {
            
            
            
            





        }
    }




    //if (waitTime < wait && !move)
    //{
    //you are waiting
    //  waitTime += Time.deltaTime;


    //}






}
