using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

/// <summary>
/// Sistema de save/load do jogo
/// </summary>
public class SaveSystem : MonoBehaviour
{
    private const string SAVE_PATH = "Saves/";

    [System.Serializable]
    public class SaveData
    {
        public string playerName;
        public int level;
        public int experience;
        public int currentHealth;
        public int maxHealth;
        public float posX;
        public float posY;
        public Constants.WorldType currentWorld;
        public bool[] runaDiscovered = new bool[9];
        public bool[] runaActivated = new bool[9];
        public List<int> cardsCollected = new List<int>();
    }

    public static void SaveGame(string fileName)
    {
        SaveData data = new SaveData();

        // Coletar dados
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            PlayerStats stats = player.GetStats();
            data.playerName = stats.playerName;
            data.level = stats.level;
            data.experience = stats.experience;
            data.currentHealth = stats.currentHealth;
            data.maxHealth = stats.maxHealth;
            data.posX = player.transform.position.x;
            data.posY = player.transform.position.y;
        }

        data.currentWorld = GameManager.Instance.CurrentWorld;

        // Runas
        RunaManager runaManager = RunaManager.Instance;
        if (runaManager != null)
        {
            for (int i = 0; i < 9; i++)
            {
                Runa runa = runaManager.GetRuna(i);
                if (runa != null)
                {
                    data.runaDiscovered[i] = runa.isDiscovered;
                    data.runaActivated[i] = runa.isActivated;
                }
            }
        }

        // Salvar JSON
        string json = JsonUtility.ToJson(data, true);
        string path = Application.persistentDataPath + "/" + SAVE_PATH + fileName + ".json";

        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
        System.IO.File.WriteAllText(path, json);

        Debug.Log($"Game salvo em: {path}");
        EventManager.Instance?.TriggerGameSaved(fileName);
    }

    public static SaveData LoadGame(string fileName)
    {
        string path = Application.persistentDataPath + "/" + SAVE_PATH + fileName + ".json";

        if (!System.IO.File.Exists(path))
        {
            Debug.Log("Save não encontrado!");
            return null;
        }

        string json = System.IO.File.ReadAllText(path);
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        Debug.Log($"Game carregado de: {path}");
        EventManager.Instance?.TriggerGameLoaded(fileName);

        return data;
    }

    public static bool SaveExists(string fileName)
    {
        string path = Application.persistentDataPath + "/" + SAVE_PATH + fileName + ".json";
        return System.IO.File.Exists(path);
    }
}