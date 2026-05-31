using System;

[Serializable]
public class GameConfigData
{
    public int PlayerMaxHealth = 100;
    public int PlayerMaxAmmo = 30;
    public int PlayerStartAmmo = 30;
    public float PlayerMoveSpeed = 5f;
    public float PlayerDashSpeed = 15f;
    public int EnemyMaxHealth = 50;
    public float EnemyDamage = 10f;
    public int HealthRestoreAmount = 25;
    public int AmmoRestoreAmount = 10;
}