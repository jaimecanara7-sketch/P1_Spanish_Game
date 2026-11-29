using UnityEngine;

public class BanderillaDanio : MonoBehaviour
{
    private GameManager gameManager;
    private bool haGolpeado;

    private void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !haGolpeado)
        {
            haGolpeado = true;
            gameManager.PerderVida();

            Debug.Log("¡El torero ha recibido un golpe!");

            Destroy(gameObject);
        }
        else if (!collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}