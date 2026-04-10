using UnityEngine;

/// <summary>
/// Inimigo controlado por IA
/// </summary>
public class Enemy : CombatUnit
{
    [SerializeField] protected float detectionRange = 10f;
    [SerializeField] protected float attackRange = 1f;

    private GameObject player;
    private Rigidbody2D rb;
    private bool isAggro = false;

    protected override void Start()
    {
        base.Start();
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag(Constants.PLAYER_TAG);
    }

    private void Update()
    {
        if (!isAlive) return;

        if (player != null)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);

            if (distanceToPlayer <= detectionRange)
            {
                isAggro = true;
            }

            if (isAggro && distanceToPlayer <= attackRange)
            {
                // Iniciar combate
                // TODO: Implementar transição para cena de combate
            }
        }
    }

    public bool IsAgro => isAggro;

    public override void OnDeath()
    {
        isAlive = false;
        base.OnDeath();
    }
}