using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class CreatureCaptureEntry
{
    public string creatureId;
    public bool discovered;
    public int captureCount;
    public string lastCapturedAtUtc;
}

[Serializable]
public class CreatureCollectionSave
{
    public List<CreatureCaptureEntry> entries = new List<CreatureCaptureEntry>();
}

public static class CreatureCollectionSaveService
{
    private const string FileName = "creature_collection.json";

    private static string FullPath => Path.Combine(Application.persistentDataPath, FileName);

    public static CreatureCollectionSave Load()
    {
        if (!File.Exists(FullPath))
            return new CreatureCollectionSave();

        try
        {
            string json = File.ReadAllText(FullPath);
            var loaded = JsonUtility.FromJson<CreatureCollectionSave>(json);
            return loaded ?? new CreatureCollectionSave();
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[CreatureCollectionSaveService] Falha ao carregar save: {ex.Message}");
            return new CreatureCollectionSave();
        }
    }

    public static void Save(CreatureCollectionSave data)
    {
        if (data == null)
            data = new CreatureCollectionSave();

        try
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(FullPath, json);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[CreatureCollectionSaveService] Falha ao salvar coleção: {ex.Message}");
        }
    }

    public static void MarkCaptured(ref CreatureCollectionSave save, string creatureId)
    {
        if (string.IsNullOrWhiteSpace(creatureId))
            return;

        if (save == null)
            save = new CreatureCollectionSave();

        var entry = save.entries.Find(e => e.creatureId == creatureId);

        if (entry == null)
        {
            save.entries.Add(new CreatureCaptureEntry
            {
                creatureId = creatureId,
                discovered = true,
                captureCount = 1,
                lastCapturedAtUtc = DateTime.UtcNow.ToString("o")
            });
            return;
        }

        entry.discovered = true;
        entry.captureCount += 1;
        entry.lastCapturedAtUtc = DateTime.UtcNow.ToString("o");
    }
}
