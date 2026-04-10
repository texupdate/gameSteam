using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Dados do jogador - Atributos, Estatísticas
/// </summary>
[System.Serializable]
public class PlayerStats
{
    [SerializeField] public string playerName = "Adventurer";
    [SerializeField] public int level = 1;
    [SerializeField] public int experience = 0;

    [SerializeField] public int maxHealth = 100;
    [SerializeField] public int currentHealth = 100;

    [SerializeField] public int maxMana = 50;
    [SerializeField] public int currentMana = 50;

    [SerializeField] public int attack = 10;
    [SerializeField] public int defense = 5;
    [SerializeField] public int agility = 8;
    [SerializeField] public int intelligence = 6;

    public bool IsAlive => currentHealth > 0;

    public void TakeDamage(int damage)
    {
        int actualDamage = Mathf.Max(1, damage - defense / 2);
        currentHealth = Mathf.Max(0, currentHealth - actualDamage);
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
    }

    public void UseMana(int amount)
    {
        currentMana = Mathf.Max(0, currentMana - amount);
    }

    public void RestoreMana(int amount)
    {
        currentMana = Mathf.Min(maxMana, currentMana + amount);
    }

    public bool CanUseMana(int amount)
    {
        return currentMana >= amount;
    }

    public void AddExperience(int exp)
    {
        experience += exp;
        // TODO: Implementar sistema de levels
    }
}

/// <summary>
/// Controlador do jogador - Movimento, Entrada de Dados
/// </summary>
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = Constants.PLAYER_SPEED;
    [SerializeField] private float tileSize = 1f;

    private Vector3 moveDirection = Vector3.zero;
    private Rigidbody2D rb;
    private PlayerStats stats;
    private Animator animator;
    private bool isMoving = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        stats = new PlayerStats();

        // Trigger event de spawn
        EventManager.Instance?.TriggerPlayerSpawned(gameObject);
    }

    private void Update()
    {
        HandleInput();
        UpdateAnimation();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void HandleInput()
    {
        // Obter input de direção
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        moveDirection = new Vector3(horizontal, vertical, 0).normalized;

        isMoving = moveDirection.magnitude > 0;
    }

    private void Move()
    {
        if (isMoving && !GameManager.Instance.IsPaused)
        {
            rb.velocity = moveDirection * moveSpeed;
        }
        else
        {
            rb.velocity = Vector3.zero;
        }
    }

    private void UpdateAnimation()
    {
        if (animator == null) return;

        if (isMoving)
        {
            animator.SetFloat("MoveX", moveDirection.x);
            animator.SetFloat("MoveY", moveDirection.y);
            animator.SetBool("IsMoving", true);
        }
        else
        {
            animator.SetBool("IsMoving", false);
        }
    }

    public PlayerStats GetStats()
    {
        return stats;
    }

    public void TakeDamage(int damage)
    {
        stats.TakeDamage(damage);
        if (!stats.IsAlive)
        {
            Die();
        }
    }

    private void Die()
    {
        EventManager.Instance?.TriggerPlayerDied(gameObject);
        Destroy(gameObject);
    }
}