using UnityEditor;
using UnityEngine;

public partial class MasterDataImporter
{
    const string url_Monster = "https://docs.google.com/spreadsheets/d/e/2PACX-1vT53NQR_ntN2k95k51cKQ2Wr8QgbCQC_1hdx2DYbWjGCs6MlwkRLlaF4xRmMRxbKYRlO0xF0povlY8X/pub?output=csv";

    public static void ImportMonsters()
    {
        FetchAndImport(url_Monster, "Monsters", ParseMonster);
    }

    static void ParseMonster(string[] v, string folder)
    {
        string id = v[0].Trim();
        MonsterData data = GetOrCreateSO<MonsterData>(id, folder);

        data.enemyID = id;
        data.enemyName = v[1].Trim();

        int.TryParse(v[2], out data.spriteType);

        System.Enum.TryParse(v[3].Trim(), out MonsterRank rank);
        data.myRank = rank;

        float.TryParse(v[4], out data.health);
        float.TryParse(v[5], out data.speed);

        data.isEnemy = v[6].Trim().ToUpper() == "TRUE";

        float.TryParse(v[7], out data.damage);

        data.isStatic = v[8].Trim().ToUpper() == "TRUE";

        float.TryParse(v[9], out data.spriteScale);
        int.TryParse(v[10], out data.score);

        data.isBoss = v[11].Trim().ToUpper() == "TRUE";
        data.info = v[12].Trim();

        string prefabName = v[13].Trim();
        data.enemyPrefab = Resources.Load<GameObject>($"Prefabs/Monsters/{prefabName}");

        data.behaviorId = v[14].Trim();

        data.projectileId = v[15].Trim();

        data.patternGroupId = v[16].Trim();

        EditorUtility.SetDirty(data);
    }
}
