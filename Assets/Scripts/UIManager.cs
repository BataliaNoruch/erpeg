using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{

    public PlayerController playerController;
    public Slider hpSlider;
    public Slider manaSlider;
    public GameObject pauseMenu;

    public bool stopGame;

    // Start is called before the first frame update
    void Start()
    {
        pauseMenu.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        UpdatePlayerHP();
        UpdatePlayerMana();

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (Time.timeScale == 1)
            {
                Time.timeScale = 0;
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                pauseMenu.SetActive(true);

            }
            else
            {
                Time.timeScale = 1;
                pauseMenu.SetActive(false);
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;

            }
        }

    }

    private void UpdatePlayerHP()
    {
        hpSlider.value = playerController.hp;
    }

    private void UpdatePlayerMana()
    {
        manaSlider.value = playerController.mana;
    }

    public string PrintItems(List<string> lista)
    {
        string text = "";
        string lastItem = "";
        int duplicates = 0;
        lista.Sort();
        foreach (var item in lista)
        {

            if (lastItem != "")
            {
                if (item != lastItem)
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
        else if (duplicates > 1)
        {
            text += lastItem.ToString() + " x" + duplicates + "\n";
        }
        return text;
    }


}
