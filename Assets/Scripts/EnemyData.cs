using UnityEngine;

/// <summary>
/// ScriptableObject for enemy data configuration.
/// Allows easy tweaking of enemy stats without code changes.
/// </summary>
[CreateAssetMenu(fileName = "New Enemy Data", menuName = "Survival Game/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("Basic Stats")]
    public string enemyName = "Wolf Enemy";
    public float maxHealth = 20f;
    public float moveSpeed = 2f;
    public int damage = 10;
    
    [Header("Combat")]
    public float attackRange = 1.5f;
    public float attackCooldown = 1f;
    public float damagePerSecond = 10f;
    
    [Header("Rewards")]
    public int boneDropChance = 100; // Percentage
    public int boneDropAmount = 1;
    public int experienceReward = 10;
    
    [Header("Visual")]
    public Color enemyColor = Color.gray;
    public float scale = 1f;
}
