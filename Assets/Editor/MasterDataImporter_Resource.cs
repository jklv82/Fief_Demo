using UnityEditor;
using UnityEngine;

public partial class MasterDataImporter
{
    const string url_Resource = "https://docs.google.com/spreadsheets/d/e/2PACX-1vRUAq10c9Xv45orGiPdKdIhcRBc7_JABxLWONl7dwBIuSO6r4VilwVpDrG7J86-iGO5fotQR8PS_peT/pub?output=csv";
    #region---파싱한 리소스 가져오기
    public static void ImportResource()
    {
        FetchAndImport(url_Resource, "Resource", ParseResource);
    }
    #endregion
    #region---리소스 파싱 함수
    static void ParseResource(string[] v, string folder)
    {
        string id = v[0].Trim();

        ResourceData data = GetOrCreateSO<ResourceData>(id, folder);

        data.id = id;
        data.resourceName = v[1].Trim();

        if (System.Enum.TryParse(v[2].Trim(), true, out TerritoryResourceType type))
        {
            data.resourceType = type;
        }

        data.desc = v[3].Trim();

        string iconName = v[4].Trim();
        data.resourceIcon = Resources.Load<Sprite>($"Sprites/Resource/{iconName}");

        if (data.resourceIcon == null)
        {
            Debug.LogWarning($"[Resource Import Warning] {id} 아이콘을 찾을 수 없습니다: Resources/Sprites/Resource/{iconName}");
        }

        EditorUtility.SetDirty(data);
    }
    #endregion
}
