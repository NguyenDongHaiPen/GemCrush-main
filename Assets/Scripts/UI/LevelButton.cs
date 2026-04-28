using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelButton : MonoBehaviour
{
    [Header("Active Stuff")]
    public bool isActive;
    public Sprite activeSprite;
    public Sprite lockedSprite;
    private Image buttonImage;
    private Button myButton;
    private int starsActive; //track earned stars

    [Header("Level UI")]
    public Image[] stars;
    public TextMeshProUGUI levelText;
    public int level;
    public GameObject confirmPanel;

    private GameData gameData;

    void Start()
    {
        gameData = FindObjectOfType<GameData>(); // Reference the singleton
        buttonImage = GetComponent<Image>();
        myButton = GetComponent<Button>();

        LoadData();
        ShowLevel();
        DecideSprite();
        ActivateStars();
    }

    void LoadData()
    {
        // Is game data present?
        if (gameData != null)
        {
            //Decide if the level is active
            if(gameData.saveData.isActive[level - 1])
            {
                isActive = true;
            }else{
                isActive = false;
            }
            starsActive = gameData.saveData.stars[level - 1];
        }
    }

    void ShowLevel()
    {
        levelText.text = "" + level;
    }

    void DecideSprite()
    {
        if (isActive)
        {
            buttonImage.sprite = activeSprite;
            myButton.enabled = true;
            levelText.enabled = true;
        }
        else
        {
            buttonImage.sprite = lockedSprite;
            myButton.enabled = false;
            levelText.enabled = false;
        }
    }

    void ActivateStars()
    {
        // Activate only the number of stars earned [15]
        for (int i = 0; i < starsActive; i++)
        {
            stars[i].enabled = true;
        }
    }

    public void ConfirmPanel()
    {
        confirmPanel.GetComponent<ConfirmPanel>().level = level;
        confirmPanel.SetActive(true);
    }
}