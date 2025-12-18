using Unity.VisualScripting;
using UnityEngine;

public class BooBoss : MonoBehaviour
{
    [SerializeField] float lives = 20;
    [SerializeField] float speed = 1;
    [SerializeField] int enemiePoint = 1;
    [SerializeField] int scorePoint = 1;

    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            speed *= -1;
            AldatuEtsaiaNoranzkoa();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Boo") || other.gameObject.layer == LayerMask.NameToLayer("Spikes"))
        {
            speed *= -1;
            AldatuEtsaiaNoranzkoa();  
        }

        if (other.gameObject.layer == LayerMask.NameToLayer("Izartxoak"))
        {
            lives--;
            if (lives <= 0)
            {
                FindAnyObjectByType<GameSession>().AddEnemie(enemiePoint);
                FindAnyObjectByType<GameSession>().AddToScore(scorePoint);
                Destroy(gameObject);
            }
            
        }
    }

    void AldatuEtsaiaNoranzkoa()
    {
        transform.localScale = new Vector2(-(Mathf.Sign(rb.linearVelocity.x)) * 3f, 3f);
    }
}