using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

// This class holds the data we want to save and serialize [5]
[Serializable]
public class SaveData
{
    public bool[] isActive;
    public int[] highScores;
    public int[] stars;
}

public class GameData : MonoBehaviour
{
    public SaveData saveData;
    public static GameData gameData;

    void Awake()
    {
        // Singleton pattern: ensure only one GameData object exists 
        if (gameData == null)
        {
            DontDestroyOnLoad(this.gameObject);
            gameData = this;
        }
        else
        {
            Destroy(this.gameObject);
        }
        
        Load(); // Load data as soon as the object wakes up 
    }

    public void Save()
    {
        // Create binary formatter and open/create the save file 
        BinaryFormatter formatter = new BinaryFormatter();
        FileStream file = File.Open(Application.persistentDataPath + "/player.dat", FileMode.Create);

        SaveData data = new SaveData();
        data = saveData;

        // Serialize the data to the file and close it 
        formatter.Serialize(file, data);
        file.Close();
        Debug.Log("Saved");
    }

    public void Load()
    {
        // Check if the file exists before trying to load it 
        if (File.Exists(Application.persistentDataPath + "/player.dat"))
        {
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream file = File.Open(Application.persistentDataPath + "/player.dat", FileMode.Open);

            // Deserialize the binary file back into the SaveData format 
            saveData = (SaveData)formatter.Deserialize(file);
            file.Close();
            Debug.Log("Loaded");
        }
    }

    void OnDisable()
    {
        Save(); // Automatically save when the object is disabled 
    }
}