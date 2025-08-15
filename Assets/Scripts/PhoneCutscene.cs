using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class PhoneCutscene : MonoBehaviour
{
    public GameObject phone;
    public GameObject dialogBox;
    public TextMeshProUGUI dialog;
    public FirstPersonLook camera;
    public FirstPersonAudio audio;
    public FirstPersonMovement movement;
    public Jump jump;
    public Crouch crouch;
    public Canvas canvas;

    public string NumerDialogu = "0";
    //soundphone

    // Start is called before the first frame update
    void Start()
    {
        StartCutscene();
        audio.enabled = false;
        camera.enabled = false;
        movement.enabled = false;
        jump.enabled = false;  
        crouch.enabled = false;
        canvas.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.anyKeyDown && NumerDialogu == "1")
        {
            Rotacja(dialogBox);
            dialog.text = ("[1] TAK         [2] NIE");
            NumerDialogu = "2";
        }
        else if (Input.GetKeyDown(KeyCode.Alpha1) && NumerDialogu == "2")
        {
            Rotacja(dialogBox);
            dialog.text = ("Super! Wyœlê ci liste zakupów smsem :)");
            NumerDialogu = "3a";
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2) && NumerDialogu == "2")
        {
            Rotacja(dialogBox);
            dialog.text = ("Bardzo œmieszne. Przesy³am ci liste zakupów.");
            NumerDialogu = "3b";
            
        }
        else if (NumerDialogu == "3a" && Input.anyKeyDown || NumerDialogu == "3b" && Input.anyKeyDown)
        {
            phone.SetActive(false);
            dialogBox.SetActive(false);
            dialog.enabled = false;
            audio.enabled = true;
            camera.enabled = true;
            movement.enabled = true;
            jump.enabled = true;
            crouch.enabled = true;
            canvas.enabled = true;

        }
    }


    void Rotacja(GameObject dialogTheBox)
    {
        //dialogTheBox.transform.RotateA(transform.position, transform.right, 180f);
        dialogTheBox.transform.Rotate(new Vector3(180, 0, 0));
    }

    void StartCutscene()
        {
            phone.SetActive(true);
            dialogBox.SetActive(true);
            dialog.enabled = true;
            dialog.text = ("Halo, jesteœ ju¿ w sklepie?");
        NumerDialogu = "1";

          
        }


    


}
