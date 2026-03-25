using Fusion;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : NetworkBehaviour
{
    [Header("Health Settings")]
    public int maxHP = 100;

    [Header("Contact Damage")]
    public int contactDamage = 10;
    public float contactDamageCooldown = 0.5f;

    [Header("UI")]
    public Slider healthBar;
    public Text healthText;

    [Header("Effects")]
    public ParticleSystem hitEffect;
    public AudioClip hurtSound;
    public AudioClip deathSound;

    private Animator animator;
    private AudioSource audioSource;
    private bool isDead;
    private float lastContactDamageTime;
    private PlayerController playerController;
    private Renderer playerRenderer;
    private int lastRenderedHP = -1;
    private bool deathApplied;

    [Networked] public int CurrentHP { get; set; }
    [Networked] public NetworkBool NetworkIsDead { get; set; }

    void Awake()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        playerController = GetComponent<PlayerController>();
        playerRenderer = GetComponentInChildren<Renderer>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    public override void Spawned()
    {
        if (Object == null || Object.HasStateAuthority)
            CurrentHP = maxHP;

        if (healthBar != null)
            healthBar.maxValue = maxHP;

        RefreshHealthUI();
    }

    void Start()
    {
        if (healthBar != null)
            healthBar.maxValue = maxHP;

        RefreshHealthUI();
    }

    public override void Render()
    {
        if (lastRenderedHP != CurrentHP)
        {
            lastRenderedHP = CurrentHP;
            RefreshHealthUI();
        }

        if (NetworkIsDead && !deathApplied)
            ApplyDeathState();
    }

    public void TakeDamage(int dmg)
    {
        if (NetworkIsDead)
            return;

        if (Object != null && !Object.HasStateAuthority)
            return;

        CurrentHP = Mathf.Max(0, CurrentHP - dmg);

        if (animator != null)
            animator.SetTrigger("Hit");

        if (audioSource != null && hurtSound != null)
            audioSource.PlayOneShot(hurtSound);

        if (hitEffect != null)
            hitEffect.Play();

        StartCoroutine(FlashRed());
        RefreshHealthUI();

        if (CurrentHP <= 0)
            Die();
    }

    void RefreshHealthUI()
    {
        if (healthBar != null)
            healthBar.value = CurrentHP;

        if (healthText != null)
            healthText.text = $"{CurrentHP}/{maxHP}";
    }

    System.Collections.IEnumerator FlashRed()
    {
        if (playerRenderer != null)
        {
            Color originalColor = playerRenderer.material.color;
            playerRenderer.material.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            playerRenderer.material.color = originalColor;
        }
    }

    public void Heal(int amount)
    {
        if (NetworkIsDead)
            return;

        if (Object != null && !Object.HasStateAuthority)
            return;

        CurrentHP = Mathf.Min(CurrentHP + amount, maxHP);
        RefreshHealthUI();
    }

    void OnTriggerEnter(Collider other)
    {
        TryContactDamage(other.gameObject);
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        TryContactDamage(hit.gameObject);
    }

    void TryContactDamage(GameObject other)
    {
        if (NetworkIsDead)
            return;

        if (Object != null && !Object.HasStateAuthority)
            return;

        if (!other.CompareTag("Enemy"))
            return;

        if (Time.time - lastContactDamageTime < contactDamageCooldown)
            return;

        lastContactDamageTime = Time.time;
        TakeDamage(contactDamage);
    }

    void Die()
    {
        if (NetworkIsDead)
            return;

        NetworkIsDead = true;
        ApplyDeathState();
    }

    void ApplyDeathState()
    {
        if (deathApplied)
            return;

        deathApplied = true;
        isDead = true;

        if (animator != null)
            animator.SetTrigger("Die");

        if (audioSource != null && deathSound != null)
            audioSource.PlayOneShot(deathSound);

        if (playerController != null)
        {
            playerController.SetDead();
            playerController.enabled = false;
        }

        Collider col = GetComponent<Collider>();
        if (col != null)
            col.enabled = false;

        if (Object == null || Object.HasInputAuthority)
            Invoke(nameof(LoadGameOverScene), 2f);
    }

    void LoadGameOverScene()
    {
        SceneManager.LoadScene("GameOver");
    }

    public bool IsDead()
    {
        return isDead || NetworkIsDead;
    }

    public float GetHealthPercent()
    {
        return maxHP <= 0 ? 0f : (float)CurrentHP / maxHP;
    }
}
