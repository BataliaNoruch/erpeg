using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class QuestManager : MonoBehaviour
{

    public GameObject questPic;
    public TextMeshProUGUI questText;
    public GameObject[] food;
    private List<string> foodList = new List<string>();
    private int foodCount = 8;
    private List<string> questList = new List<string>();
    public UIManager uIManager;

    public HitController hitController;


    // Start is called before the first frame update
    void Start()
    {
        food = GameObject.FindGameObjectsWithTag("Food");
        foreach (var f in food) {
            foodList.Add(f.name);
        }

        for (int i = 0; i < foodCount; i++)
        {
            var ID = Random.Range(0, food.Length);
            questList.Add(foodList[ID]);
        }

        questText.text = uIManager.PrintItems(questList);
        if(questList ==  hitController.listaJedzen)
        {

        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ListaJedzen()
    {

        
        

    }
}
