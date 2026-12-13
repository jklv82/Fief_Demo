using UnityEngine;

public enum ProjectileType
{
    Straight,
    Arc,
    Fall,
    Homing
}

[CreateAssetMenu(fileName = "ProjectileData", menuName = "ScriptableObject/ProjectileData")]
public class ProjectileData : ScriptableObject
{
    public string projectileId;
    public string projectileName;
    public ProjectileType projectileType;

    [Header("# Prefab")]
    public string prefabName;
    public GameObject projectilePrefab;

    [Header("# Stat")]
    public float speed;
    public float damage;
    public float lifeTime;
    public float radius;
    public int pierce;
    public bool isHoming;
    public bool rotateToDir;

    [Header("# Info")]
    [TextArea]
    public string desc;
}