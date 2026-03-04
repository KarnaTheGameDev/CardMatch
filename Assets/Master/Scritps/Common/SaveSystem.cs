using System.IO;
using UnityEngine;

public static class SaveSystem
{
    private static string path => Application.persistentDataPath + "/save.json";

    public static void Save(int score, int moves, int matchedPairs)
    {
        SaveData data = new SaveData
        {
            score = score,
            moves = moves,
            matchedPairs = matchedPairs
        };

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(path, json);
    }

    public static SaveData Load()
    {
        if (!File.Exists(path)) return null;

        string json = File.ReadAllText(path);
        return JsonUtility.FromJson<SaveData>(json);
    }

    public static bool HasSave() => File.Exists(path);

    public static void ClearSave()
    {
        if (File.Exists(path))
            File.Delete(path);
    }
}