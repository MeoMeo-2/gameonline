using UnityEngine;

public class BossAttackHitbox : MonoBehaviour
{
    public int damage = 50;
    public float attackCooldown = 1f;

    private float lastAttackTime;

    void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
        if (playerHealth == null || !playerHealth.HasStateAuthority)
            return;

        if (Time.time - lastAttackTime < attackCooldown)
            return;

        if (playerHealth.IsDead())
            return;

        playerHealth.TakeDamage(damage);
        lastAttackTime = Time.time;

        Animator anim = GetComponentInParent<Animator>();
        if (anim != null)
            anim.SetTrigger("Attack");
    }
}
