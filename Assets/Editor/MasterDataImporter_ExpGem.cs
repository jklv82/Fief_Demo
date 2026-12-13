using UnityEditor;
using UnityEngine;

public partial class MasterDataImporter
{
    const string url_Exp = "https://docs.google.com/spreadsheets/d/e/2PACX-1vT91hgrmG42FBs6hQ7fYDJcCJ08X4ZnvCK-8jTFX1xrZUFRzBpXWt7tm1cV9XsAUHPGVxiy_gjDhhLn/pub?output=csv";

    public static void ImportExpGem()
    {
        FetchAndImport(url_Exp, "ExpGems", ParseExpGem);
    }

    // --- [1] 경험치 파싱 로직 ---
    static void ParseExpGem(string[] v, string folder)
    {
        string id = v[0].Trim();
        ExpGemData data = GetOrCreateSO<ExpGemData>(id, folder);
        data.gemID = id;
        data.gemName = v[1].Trim();
        System.Enum.TryParse(v[2].Trim(), out GemType type);
        data.gemType = type;
        float.TryParse(v[3], out data.expAmount);

        data.dropRates = ParseDropRates(v[4], v[5]);

        string prefabName = v[6].Trim();
        data.gemPrefab = Resources.Load<GameObject>($"Prefabs/Exp/{prefabName}");
        EditorUtility.SetDirty(data);
    }
}
