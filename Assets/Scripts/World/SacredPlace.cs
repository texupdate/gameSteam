using UnityEngine;

/// <summary>
/// Local Sagrado - Lugar onde as runas podem ser reveladas
/// </summary>
public class SacredPlace : MonoBehaviour
{
    [SerializeField] private int runaIndex = 0;
    [SerializeField] private string locationName = "Sacred Place";
    [SerializeField] private ParticleSystem magicEffect;
    [SerializeField] private float interactionRange = 3f;

    private Runa runa;
    private bool canInteract = false;
    private PlayerController player;

    private void Start()
    {
        gameObject.tag = Constants.SACRED_PLACE_TAG;
        runa = RunaManager.Instance.GetRuna(runaIndex);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(Constants.PLAYER_TAG))
        {
            player = collision.GetComponent<PlayerController>();
            canInteract = true;
            Debug.Log($"Você chegou em {locationName}. Pressione E para revelar a runa");
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (canInteract && Input.GetKeyDown(KeyCode.E))
        {
            RevealRuna();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(Constants.PLAYER_TAG))
        {
            player = null;
            canInteract = false;
        }
    }

    private void RevealRuna()
    {
        if (runa != null && !runa.isDiscovered)
        {
            RunaManager.Instance.DiscoverRuna(runaIndex);
            if (magicEffect != null)
            {
                magicEffect.Play();
            }
            Debug.Log($"Runa revelada: {runa.runaName}!");
        }
    }
}