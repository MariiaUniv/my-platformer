using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<PlayerRespawn>(out var respawn))
        {
            respawn.SetCheckpoint(transform.position);

            // Контрольна точка — природний момент зберегтися:
            // гравець щойно чогось досяг, і саме це не можна втратити
            SaveSystem.Save(GameProgress.ToData());
        }

    }
}
