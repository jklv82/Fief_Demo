using UnityEngine;

public enum MonsterMoveType
{
    Chase,
    FlyingChase,
    KeepDistance,
    BossPattern
}

public enum MonsterAttackType
{
    Contact,
    Ranged,
    BossPattern
}

[CreateAssetMenu(fileName = "MonsterBehaviorData", menuName = "ScriptableObject/MonsterBehaviorData")]
public class MonsterBehaviorData : ScriptableObject
{
    public string behaviorId;

    [Header("# Move")]
    public MonsterMoveType moveType;
    public MonsterAttackType attackType;
    public float detectRange;
    public float attackRange;
    public float keepDistance;
    public float stopDistance;

    [Header("# Attack")]
    public float attackCooldown;
    public float castTime;
    public bool canFly;
    public float contactDamageInterval;

    [Header("# Info")]
    [TextArea]
    public string desc;
}