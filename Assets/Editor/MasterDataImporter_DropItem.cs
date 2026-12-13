using UnityEditor;
using UnityEngine;

public partial class MasterDataImporter
{
    const string url_Item = "https://docs.google.com/spreadsheets/d/e/2PACX-1vRFsAVKrlUVHm_-4HhbB-PZF-wTXpWwQNRC1TNl_6d5zDSxrsxbtuRUL3p8vh5QqxjFdx6q9tBEwtlP/pub?output=csv";

    public static void ImportDropItem()
    {
        FetchAndImport(url_Item, "DropItem", ParseItem);
    }

    // --- [2] 아이템 파싱 로직 ---
    static void ParseItem(string[] v, string folder)
    {
        string id = v[0].Trim();
        SpecialItemData data = GetOrCreateSO<SpecialItemData>(id, folder);
        data.itemID = id;
        data.itemName = v[1].Trim();
        System.Enum.TryParse(v[2].Trim(), out SpecialItemType type);
        data.itemType = type;
        float.TryParse(v[3], out data.value);
        data.dropRates = ParseDropRates(v[4], v[5]);

        int.TryParse(v[6], out data.Duration);
        int.TryParse(v[7], out data.Radius);
        string prefabName = v[8].Trim();
        data.itemPrefab = Resources.Load<GameObject>($"Prefabs/DropItem/{prefabName}");
        EditorUtility.SetDirty(data);
    }
}
