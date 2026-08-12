using System.IO;
using UnityEngine;

public class Save
{
    private int _saveId;
    public Save(int saveId)
    {
        _saveId = saveId;
    }
    public int SaveId { get => _saveId; }
}
public class SaveSystemSpaceShotter : MonoBehaviour
{
    public void SaveButton()
    {
        SaveGame();
    }
    public void LoadButton()
    {
        LoadGame();
    }
    private void SaveGame()
    {
        Save save = new Save(1);
        string json = JsonUtility.ToJson(save);
        JsonUtility.ToJson(json);
        string path = Application.persistentDataPath + "/save.json";
        File.WriteAllText(path, json);
        GameController.Instance.OnSaveGame.Invoke();
        print("Salvou");
    }
    private void LoadGame()
    {
        if (!File.Exists(Application.persistentDataPath + "/save.json"))
            return;

        string json = File.ReadAllText(Application.persistentDataPath + "/save.json");
        Save save = JsonUtility.FromJson<Save>(json);
        GameController.Instance.OnLoadGame.Invoke();
        print("carregou");
    }
}
