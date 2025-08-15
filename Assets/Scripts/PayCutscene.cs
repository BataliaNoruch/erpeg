using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PayCutscene : MonoBehaviour
{

    public TextMeshProUGUI payText;
    public GameObject dialogueBox;

    public string NumerDialogu = "0";

    // Start is called before the first frame update
    void Start()
    {
        dialogueBox.SetActive(false);
        payText.enabled = false;
        //StartCutscene();
    }

    // Update is called once per frame
    void Update()
    {
        //if collider + press e  >> START

        if (Input.anyKeyDown && NumerDialogu == "1")
        {
            payText.text = ("...");
            NumerDialogu = "2";
        }
        else if (Input.anyKeyDown && NumerDialogu == "2")
        {
            payText.text = ("To wszystko?");
            NumerDialogu = "3";
        }
        else if (Input.anyKeyDown && NumerDialogu == "3" || Input.anyKeyDown && NumerDialogu == "5a")
        {
            Rotacja(dialogueBox);
            payText.text = ("[1] TAK         [2] NIE");
            NumerDialogu = "4";
        }
        else if (Input.GetKeyDown(KeyCode.Alpha1) && NumerDialogu == "4")
            //jesli jest za ma³o
        {
            Rotacja(dialogueBox);
            payText.text = ("Na pewno?");
            NumerDialogu = "5a";
        }
        else if (Input.GetKeyDown(KeyCode.Alpha1) && NumerDialogu == "3")
            //jesli jest oki
        {
            Rotacja(dialogueBox);
            payText.text = ("Mogê byæ winna grosika?");
            NumerDialogu = "5b";
        }
        else if (Input.anyKeyDown && NumerDialogu == "5b")
        {
            Rotacja(dialogueBox);
            payText.text = ("[1] NIE         [2] NIE");
            NumerDialogu = "6";
        }
        else if (Input.GetKeyDown(KeyCode.Alpha1) && NumerDialogu == "6" || Input.GetKeyDown(KeyCode.Alpha2) && NumerDialogu == "6")
        {
            Rotacja(dialogueBox);
            payText.text = ("...");
            NumerDialogu = "7";
        }
        else if (Input.anyKeyDown && NumerDialogu == "7")
        {
            payText.text = ("Nie?");
            NumerDialogu = "8";
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2) && NumerDialogu == "4")
        {

            dialogueBox.SetActive(false);
            payText.enabled = false;
        }


    }

    void Rotacja(GameObject dialogTheBox)
    {
        //dialogTheBox.transform.RotateA(transform.position, transform.right, 180f);
        dialogTheBox.transform.Rotate(new Vector3(180, 0, 0));
    }

    void StartCutscene()
    {
        dialogueBox.SetActive(true);
        payText.enabled = true;
        payText.text = ("Dzieñ dobry, zapraszam do kasy.");
        NumerDialogu = "1";
    }
}
