using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class ManaInteraction : MonoBehaviour
{
    public Collider triggerCollider;
    public TextMeshProUGUI manaText;
    public PlayerController playerController;

    // Start is called before the first frame update
    void Start()
    {
        manaText.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            manaText.enabled = true;

        }
        
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            manaText.enabled = false;

        }
    }
}
