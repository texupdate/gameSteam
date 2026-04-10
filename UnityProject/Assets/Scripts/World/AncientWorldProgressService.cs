using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AncientWorldProgressData
{
    public string currentAreaId = "TENYA";
    public List<string> unlockedRunes = new List<string>();
    public List<string> visitedAreas = new List<string>();
    public bool worldCompleted;
}

public static class AncientWorldProgressService
{
    private const string SaveKey = "AncientWorld_Progress_v1";

    public static AncientWorldProgressData Load()
    {
        if (!PlayerPrefs.HasKey(SaveKey))
            return CreateDefault();

        var raw = PlayerPrefs.GetString(SaveKey, string.Empty);
        if (string.IsNullOrWhiteSpace(raw))
            return CreateDefault();

        try
        {
            var data = JsonUtility.FromJson<AncientWorldProgressData>(raw);
            return data ?? CreateDefault();
        }
        catch
        {
            return CreateDefault();
        }
    }

    public static void Save(AncientWorldProgressData data)
    {
        if (data == null)
            data = CreateDefault();

        var raw = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(SaveKey, raw);
        PlayerPrefs.Save();
    }

    public static AncientWorldProgressData CreateDefault()
    {
        return new AncientWorldProgressData
        {
            currentAreaId = "TENYA",
            unlockedRunes = new List<string>(),
            visitedAreas = new List<string> { "TENYA" },
            worldCompleted = false
        };
    }
}
