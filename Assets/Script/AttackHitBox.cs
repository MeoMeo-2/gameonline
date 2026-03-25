using Fusion;
using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    public int damage = 20;
    public string targetTag = "Enemy";

    private Collider hitbox;
    private bool hasHit;
    private Rigidbody rb;
    private GameObject owner;

    void Awake()
    {
        hitbox = GetComponent<Collider>();
        if (hitbox == null)
            hitbox = gameObject.AddComponent<BoxCollider>();

        hitbox.enabled = false;
        hitbox.isTrigger = true;

        rb = GetComponent<Rigidbody>();
        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody>();

        rb.isKinematic = true;
        rb.useGravity = false;
        owner = transform.root.gameObject;
    }

    public void EnableHitbox()
    {
        hasHit = false;
        hitbox.enabled = true;
    }

    public void DisableHitbox()
    {
        hitbox.enabled = false;
    }

    void OnTriggerEnter(Collider other)
    {
        NetworkObject ownerNetworkObject = owner.GetComponent<NetworkObject>();
        if (ownerNetworkObject != null && !ownerNetworkObject.HasStateAuthority)
            return;

        if (other.transform.root == owner.transform)
            return;

        if (hasHit)
            return;

        if (!other.CompareTag(targetTag))
            return;

        EnemyHealth enemyHealth = other.GetComponentInParent<EnemyHealth>();
        if (enemyHealth != null && !enemyHealth.IsDead())
        {
            enemyHealth.TakeDamage(damage);
            hasHit = true;
            return;
        }

        BossHealth bossHealth = other.GetComponentInParent<BossHealth>();
        if (bossHealth != null && !bossHealth.IsDead())
        {
            bossHealth.TakeDamage(damage);
            hasHit = true;
            return;
        }

        if (targetTag != "Player")
            return;

        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
        if (playerHealth != null && !playerHealth.IsDead())
        {
            playerHealth.TakeDamage(damage);
            hasHit = true;
        }
    }
}
