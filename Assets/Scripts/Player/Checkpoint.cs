using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("Підсвітка")]
    [SerializeField] private GameObject glow;              // дочірнє світло (Light 2D)
    [SerializeField] private SpriteRenderer sprite;        // спрайт статуї
    [SerializeField] private Color activeColor = new Color(1f, 0.95f, 0.6f);

    private bool activated;

    private void Awake()
    {
        // На старті світло вимкнене
        if (glow != null) glow.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<PlayerRespawn>(out var respawn))
        {
            respawn.SetCheckpoint(transform.position);

            // Контрольна точка — природний момент зберегтися:
            // гравець щойно чогось досяг, і саме це не можна втратити
            SaveSystem.Save(GameProgress.ToData());

            if (!activated) Activate();
        }
    }

    private void Activate()
    {
        activated = true;
        if (glow != null) glow.SetActive(true);
        if (sprite != null) sprite.color = activeColor;
    }
}
