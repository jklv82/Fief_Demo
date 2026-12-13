using UnityEditor;
using UnityEngine;

public partial class MasterDataImporter
{
    const string url_MonsterBehavior = "https://docs.google.com/spreadsheets/d/e/2PACX-1vT2chKCFLPSKnrXdTGULgYDO8UJcM6-RoFdJapqKt5t0dt3onXJYsqnR2QcPCwag7Y9LJCTSCyAf9xl/pub?output=csv";

    public static void ImportMonsterBehaviors()
    {
        FetchAndImport(url_MonsterBehavior, "MonsterBehavior", ParseMonsterBehavior);
    }

    static void ParseMonsterBehavior(string[] v, string folder)
    {
        string id = v[0].Trim();
        MonsterBehaviorData data = GetOrCreateSO<MonsterBehaviorData>(id, folder);

        data.behaviorId = id;

        System.Enum.TryParse(v[1].Trim(), out MonsterMoveType moveType);
        data.moveType = moveType;

        System.Enum.TryParse(v[2].Trim(), out MonsterAttackType attackType);
        data.attackType = attackType;

        float.TryParse(v[3], out data.detectRange);
        float.TryParse(v[4], out data.attackRange);
        float.TryParse(v[5], out data.keepDistance);
        float.TryParse(v[6], out data.stopDistance);
        float.TryParse(v[7], out data.attackCooldown);
        float.TryParse(v[8], out data.castTime);

        data.canFly = v[9].Trim().ToUpper() == "TRUE";

        float.TryParse(v[10], out data.contactDamageInterval);

        data.desc = v[11].Trim();

        EditorUtility.SetDirty(data);
    }
}