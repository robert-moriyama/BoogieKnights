using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public Collider2D HitboxCollider;
    
    private float attackCooldownTimer = 0f;

    public void Update()
    {
        if (attackCooldownTimer > 0)
        {
            attackCooldownTimer -= Time.deltaTime;
        }
    }
    
    public void EnableHitbox()
    {
        HitboxCollider.enabled = true;
    }

    public void DisableHitbox()
    {
        HitboxCollider.enabled = false;
    }

    public void OnHitboxCollidedWithPlayer(Collider2D playerCollider)
    {
        if (attackCooldownTimer > 0)
        {
            return;
        }
        
        DisableHitbox();
        PlayerHealth playerHealth = playerCollider.GetComponent<PlayerHealth>();
        playerHealth.ChangeHealth(GameParameters.EnemyDamage);
        
        attackCooldownTimer = GameParameters.EnemyAttackCooldownSeconds;
    }
}
