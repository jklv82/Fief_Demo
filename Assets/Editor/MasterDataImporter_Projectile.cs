using UnityEditor;
using UnityEngine;

public partial class MasterDataImporter
{
    const string url_Projectile = "https://docs.google.com/spreadsheets/d/e/2PACX-1vSt0JqGul1KTvQS-K7_MvX2wL7toj3rvY_kSjk_xHEJtmcvoaEezF1B5xXM2436CB6jK9Xcug_KQxAp/pub?output=csv";

    public static void ImportProjectiles()
    {
        FetchAndImport(url_Projectile, "Projectile", ParseProjectile);
    }

    static void ParseProjectile(string[] v, string folder)
    {
        string id = v[0].Trim();
        ProjectileData data = GetOrCreateSO<ProjectileData>(id, folder);

        data.projectileId = id;
        data.projectileName = v[1].Trim();

        System.Enum.TryParse(v[2].Trim(), out ProjectileType type);
        data.projectileType = type;

        data.prefabName = v[3].Trim();
        data.projectilePrefab = Resources.Load<GameObject>($"Prefabs/Projectiles/{data.prefabName}");

        float.TryParse(v[4], out data.speed);
        float.TryParse(v[5], out data.damage);
        float.TryParse(v[6], out data.lifeTime);
        float.TryParse(v[7], out data.radius);
        int.TryParse(v[8], out data.pierce);

        data.isHoming = v[9].Trim().ToUpper() == "TRUE";
        data.rotateToDir = v[10].Trim().ToUpper() == "TRUE";

        data.desc = v[11].Trim();

        EditorUtility.SetDirty(data);
    }
}