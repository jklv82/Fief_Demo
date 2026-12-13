using UnityEditor;
using UnityEngine;

public partial class MasterDataImporter
{
    const string url_Building = "https://docs.google.com/spreadsheets/d/e/2PACX-1vTQ-3KgirpbhoE740nxXPCQ85M0iGxK1o_wo5JE4xY7ekfVD8gyyeIoqqielVXRwja0IGumusb5irwo/pub?output=csv";

    public static void ImportBuilding()
    {
        FetchAndImport(url_Building, "Building", ParseBuilding);
    }
    static void ParseBuilding(string[] v, string folder)
    {
        string id = v[0].Trim();

        BuildingData data = GetOrCreateSO<BuildingData>(id, folder);

        data.id = id;
        data.buildingName = v[1].Trim();

        if (System.Enum.TryParse(v[2].Trim(), true, out BuildingType type))
        {
            data.buildingType = type;
        }

        int.TryParse(v[3].Trim(), out data.costGold);

        data.produceResourceId = v[4].Trim();

        int.TryParse(v[5].Trim(), out data.produceAmount);

        float.TryParse(v[6].Trim(), out data.produceTime);

        int.TryParse(v[7].Trim(), out data.sizeX);

        int.TryParse(v[8].Trim(), out data.sizeZ);

        data.desc = v[9].Trim();

        if (v.Length >= 11)
        {
            string prefabName = v[10].Trim();

            if (!string.IsNullOrEmpty(prefabName))
            {
                data.buildingPrefab = Resources.Load<GameObject>($"Prefabs/Building/{prefabName}");

                if (data.buildingPrefab == null)
                {
                    Debug.LogWarning($"[Building Import Warning] {id} �ǹ� �������� ã�� �� �����ϴ�: Resources/Prefabs/Building/{prefabName}");
                }
            }
            else
            {
                data.buildingPrefab = null;
            }
        }

        EditorUtility.SetDirty(data);
    }
}

