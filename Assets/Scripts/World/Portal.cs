using UnityEngine;

/// <summary>
/// Portal mágico que conecta os mundos
/// </summary>
public class Portal : MonoBehaviour
{
    [SerializeField] private Constants.WorldType destinationWorld;
    [SerializeField] private string destinationSceneName;
    [SerializeField] private float activationRange = 2f;
    [SerializeField] private ParticleSystem effectParticles;

    private bool isActive = false;
    private PlayerController player;

    private void Start()
    {
        gameObject.tag = Constants.PORTAL_TAG;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(Constants.PLAYER_TAG))
        {
            player = collision.GetComponent<PlayerController>();
            Debug.Log($"Portal detectado. Pressione SPACE para ir para {destinationWorld}");
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag(Constants.PLAYER_TAG) && Input.GetKeyDown(KeyCode.Space))
        {
            TravelToWorld();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(Constants.PLAYER_TAG))
        {
            player = null;
        }
    }

    private void TravelToWorld()
    {
        Debug.Log($"Viajando para {destinationWorld}");
        GameManager.Instance.ChangeWorld(destinationWorld);
        GameManager.Instance.LoadScene(destinationSceneName);
    }

    public void ActivatePortal()
    {
        isActive = true;
        if (effectParticles != null)
        {
            effectParticles.Play();
        }
    }

    public void DeactivatePortal()
    {
        isActive = false;
        if (effectParticles != null)
        {
            effectParticles.Stop();
        }
    }
}