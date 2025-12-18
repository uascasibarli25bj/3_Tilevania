using UnityEngine;

public class TxanponaHartu : MonoBehaviour
{
    [SerializeField] int txanponBalioa = 100;
    [SerializeField] AudioClip coinClip;

    bool dagoenekoHartuta = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player") && !dagoenekoHartuta)
        {
            dagoenekoHartuta = true;

            // Reproducir sonido desde el jugador (seguro)
            AudioSource playerAudio = other.GetComponent<AudioSource>();
            if (playerAudio != null && coinClip != null)
            {
                playerAudio.PlayOneShot(coinClip);
            }

            FindAnyObjectByType<GameSession>().AddToScore(txanponBalioa);
            Destroy(gameObject);
        }
    }
}
