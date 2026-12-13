using UnityEngine;

public enum BossPatternType
{
    GroundSlam,
    RockFall,
    Charge,
    StonePillar,
    ShockWave,
    ClubSlam,
    RockThrow,
    ChargeSwing,
    Enrage,
    Regeneration
}

[CreateAssetMenu(fileName = "BossPatternData", menuName = "ScriptableObject/BossPatternData")]
public class BossPatternData : ScriptableObject
{
    public string patternId;
    public string patternGroupId;
    public string patternName;
    public BossPatternType patternType;

    [Header("# Condition")]
    public int minPhase;

    [Header("# Time")]
    public float cooldown;
    public float castTime;
    public float activeTime;

    [Header("# Stat")]
    public float damage;
    public float range;
    public float radius;
    public float speed;
    public int count;
    public float interval;
    public float weight;

    [Header("# Link")]
    public string projectileId;

    [Header("# Prefab")]
    public string warningPrefabName;
    public string effectPrefabName;
    public GameObject warningPrefab;
    public GameObject effectPrefab;

    [Header("# Animation")]
    public string animTrigger;

    [Header("# Info")]
    [TextArea]
    public string desc;
}