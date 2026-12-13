using UnityEditor;
using UnityEngine;

public partial class MasterDataImporter
{
    const string url_BossPattern = "https://docs.google.com/spreadsheets/d/e/2PACX-1vQzF6trT1c8T2BOTspOEak4MoT9qLejZVT0IL-llgMCYkbRwtgZkpqqnkWc1S52JLDiSqD_o9BTMpd4/pub?output=csv";

    public static void ImportBossPatterns()
    {
        FetchAndImport(url_BossPattern, "BossPattern", ParseBossPattern);
    }

    static void ParseBossPattern(string[] v, string folder)
    {
        string id = v[0].Trim();
        BossPatternData data = GetOrCreateSO<BossPatternData>(id, folder);

        data.patternId = id;
        data.patternGroupId = v[1].Trim();
        data.patternName = v[2].Trim();

        System.Enum.TryParse(v[3].Trim(), out BossPatternType type);
        data.patternType = type;

        int.TryParse(v[4], out data.minPhase);

        float.TryParse(v[5], out data.cooldown);
        float.TryParse(v[6], out data.castTime);
        float.TryParse(v[7], out data.activeTime);
        float.TryParse(v[8], out data.damage);
        float.TryParse(v[9], out data.range);
        float.TryParse(v[10], out data.radius);
        float.TryParse(v[11], out data.speed);

        int.TryParse(v[12], out data.count);

        float.TryParse(v[13], out data.interval);
        float.TryParse(v[14], out data.weight);

        data.projectileId = v[15].Trim();

        data.warningPrefabName = v[16].Trim();
        data.effectPrefabName = v[17].Trim();

        if (!string.IsNullOrEmpty(data.warningPrefabName))
            data.warningPrefab = Resources.Load<GameObject>($"Prefabs/Warnings/{data.warningPrefabName}");
        else
            data.warningPrefab = null;

        if (!string.IsNullOrEmpty(data.effectPrefabName))
            data.effectPrefab = Resources.Load<GameObject>($"Prefabs/Effects/{data.effectPrefabName}");
        else
            data.effectPrefab = null;

        data.animTrigger = v[18].Trim();

        data.desc = v[19].Trim();

        EditorUtility.SetDirty(data);
    }
}