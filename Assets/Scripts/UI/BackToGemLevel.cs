using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToGemLevel : MonoBehaviour
{
     public string sceneToLoad;
    private GameData gameData;
    private Board board;

    void Start()
    {
        gameData = FindObjectOfType<GameData>();
        board = FindObjectOfType<Board>();
    }

    public void WinOK()
    {
        if (gameData != null)
        {
            // Unlock the next level (level + 1) in the array and save the file 
            gameData.saveData.isActive[board.level + 1] = true;
            gameData.Save();
        }
        
        SceneManager.LoadScene(sceneToLoad);
    }

    public void LoseOK()
    {
        // Simply return to the splash screen without unlocking anything 
        SceneManager.LoadScene(sceneToLoad);
    }
}