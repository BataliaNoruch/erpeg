using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HPInteraction : MonoBehaviour
{
    public Collider triggerCollider;
    public TextMeshProUGUI hpText;
    public PlayerController playerController;


    // Start is called before the first frame update
    void Start()
    {
        hpText.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            hpText.enabled = true;

        }

    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            hpText.enabled = false;

        }
    }

}
