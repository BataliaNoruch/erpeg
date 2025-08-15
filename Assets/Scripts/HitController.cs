using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEditor.Progress;

public class HitController : MonoBehaviour
{
    public AudioSource audioSource;
    //public WeaponRecoil weaponRecoil;

    public List<AudioClip> shootClips;

    public List<ParticleSystem> particleSystems;

    public ParticleSystem explosion;

    public List<AudioClip> explosionSound;

    public ParticleSystem dirtHole;
    public ParticleSystem woodHole;

    public GameObject canvasPoints;

    public Animator animator;

    public UIManager uIManager;

    

    //public Inventory inventory;
    //public FoodController foodController;

    //public Animator animator;
    //public Animation sadAnimation;

    public TargetController targetController;
    public PlayerController playerController;

    public TextMeshProUGUI zdobytoText;

    public List<string> listaJedzen = new List<string>(); 
    public float range = 100f;         // Zasiêg broni
    // Start is called before the first frame update
    void Start()
    {
       
        
        //canvasPoints.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Shoot()
    {


        int shootSoundIdx = Random.Range(0, 2);
        animator.Play("crowbar hit");
        //weaponRecoil.ApplyRecoil();
        //audioSource.PlayOneShot(shootClips[shootSoundIdx]);

        foreach (var particle in particleSystems)
        {
            particle.Play();
        }

        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0)); // Œrodek ekranu
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, range))
        {
            Debug.Log("Trafiono: " + hit.collider.name);

            GameObject hittedGameObject = hit.collider.gameObject;

            /*if (hittedGameObject.name == "Terrain")
            {
                Instantiate(dirtHole,hit.point, Quaternion.identity);
            }*/

            if (hittedGameObject.tag == "Target")
            {
                //hittedGameObject.GetComponent<MeshRenderer>().enabled = false;
                // hittedGameObject.GetComponentInChildren<MeshRenderer>().enabled = false;


                /*if (hittedGameObject.name == "Head")
                {
                    Debug.Log("trafiomno w glowe");


                    TargetController targetController = hittedGameObject.GetComponentInParent<TargetController>();

                    targetController.targetHP = targetController.targetHP - 2;

                    if (targetController.targetHP < 1)
                    {



                        Instantiate(explosion, hittedGameObject.transform.position, Quaternion.identity);*/
                int explosionSoundIdx = Random.Range(0, 2);
                var objectAS = hittedGameObject.GetComponentInParent<AudioSource>();
                //objectAS.PlayOneShot(explosionSound[explosionSoundIdx]);
                //audioSource.PlayOneShot(explosionSound[explosionSoundIdx]);
                //targetController.targetHP = targetController.targetHP - 2;
                var objTC = hittedGameObject.GetComponent<TargetController>();
                objTC.targetHP = objTC.targetHP - 20;

                if (objTC.targetHP < 1)
                {
                    //var objANIM = objTC.GetComponent<Animator>();
                    //objANIM.Play("Dying");
                    //playerController.liczbaPunktow++;
                    //canvasPoints.SetActive(true);
                    //Invoke("SetFalse", 3.0f);
                    //Animator.Play(deathAnimation, WrapMode.ClampForever);
                    //Animator.SetTrigger(deathAnimation);
                    Debug.Log("kill");


                }




                // Transform parent = hittedGameObject.transform.parent;
                // parent.GetComponent<MeshRenderer>().enabled = false;
                // hittedGameObject.GetComponent<MeshRenderer>().enabled = false;

                //}*/
            }
            /* else
             {

                 TargetController targetController = hittedGameObject.GetComponent<TargetController>();

                 targetController.targetHP--;

                 if (targetController.targetHP < 1)
                 {

                     Instantiate(explosion, hittedGameObject.transform.position, Quaternion.identity);
                     var objectAS = hittedGameObject.GetComponent<AudioSource>();
                     objectAS.PlayOneShot(explosionSound);
                     hittedGameObject.GetComponent<MeshRenderer>().enabled = false;
                     hittedGameObject.GetComponentInChildren<MeshRenderer>().enabled = false;

                 }
             }
         }*/
            if (hittedGameObject.tag == "Food")
            {
                /*if(listaJedzen.Count < 10)
                {
                    
                }
                else
                {

                }*/
                listaJedzen.Add(hittedGameObject.name);
                zdobytoText.text = uIManager.PrintItems(listaJedzen);

            }

            
         /*if (hittedGameObject.tag == "Tree")
         {
             Instantiate(woodHole, hit.point, Quaternion.identity);

         }


         if (hittedGameObject.tag == "FallenTarget")
         {
             Rigidbody rigidbody = hittedGameObject.GetComponent<Rigidbody>();

             if (rigidbody.useGravity == false)
             {
                 rigidbody.useGravity = true;
             }
             else
             {
                 Instantiate(explosion, hittedGameObject.transform.position, Quaternion.identity);
                 var objectAS = hittedGameObject.GetComponent<AudioSource>();
                 objectAS.PlayOneShot(explosionSound);
                 hittedGameObject.GetComponent<MeshRenderer>().enabled = false;
             }
         }*/
        }
    }
    public void Interact()
    {


        int shootSoundIdx = Random.Range(0, 2);
        animator.Play("crowbar hit");
        //weaponRecoil.ApplyRecoil();
        //audioSource.PlayOneShot(shootClips[shootSoundIdx]);

        foreach (var particle in particleSystems)
        {
            particle.Play();
        }

        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0)); // Œrodek ekranu
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, range))
        {
            Debug.Log("Trafiono: " + hit.collider.name);

            GameObject hittedGameObject = hit.collider.gameObject;

            if (hittedGameObject.tag == "Medkit")
            {
                playerController.hp = playerController.hp + 30;
                
            }

            if (hittedGameObject.name == "cukierki_na_wage")
            {

                playerController.mana = playerController.mana + 30;
            }

           
        }



    }

    public void InteractFood()
    {


        int shootSoundIdx = Random.Range(0, 2);
        animator.Play("crowbar hit");
        //weaponRecoil.ApplyRecoil();
        //audioSource.PlayOneShot(shootClips[shootSoundIdx]);

        foreach (var particle in particleSystems)
        {
            particle.Play();
        }

        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0)); // Œrodek ekranu
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, range))
        {
            Debug.Log("Trafiono: " + hit.collider.name);

            GameObject hittedGameObject = hit.collider.gameObject;



            if (hittedGameObject.tag == "Food")
            {
                listaJedzen.Remove(hittedGameObject.name);
                zdobytoText.text = uIManager.PrintItems(listaJedzen);

            }
        }



    }


    string PrintItems(List<string> lista)
    {
        string text = "";
        string lastItem = "";
        int duplicates = 0;
        listaJedzen.Sort();
        foreach (var item in listaJedzen)
        {
            
            if (lastItem != "")
            {
                if(item != lastItem)
                {
                    if (duplicates == 1)
                    {
                        text += lastItem.ToString() + "\n";
                    }
                    else
                    {
                        text += lastItem.ToString() + " x" + duplicates + "\n";
                    }
                    lastItem = item;
                    duplicates = 1;
                }
                else
                {
                    duplicates++;
                }
            }
            else
            {
                lastItem = item;
                duplicates++;
            }
        }

        if (duplicates == 1)
        {
            text += lastItem.ToString() + "\n";
        }
        else if(duplicates > 1)
        {
            text += lastItem.ToString() + " x" + duplicates + "\n";
        }
        return text;
    }

    void SetFalse()
    {
        canvasPoints.SetActive(false);
    }



}


