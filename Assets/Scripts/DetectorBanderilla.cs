using UnityEngine;

public class DetectorBanderilla : MonoBehaviour
{
    [SerializeField] private Rigidbody2D banderilla;

    private bool activada;

    private void Start()
    {
        banderilla.gravityScale = 0f;
        banderilla.Sleep();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !activada)
        {
            activada = true;

            banderilla.gravityScale = 0.5f;
            banderilla.WakeUp();

            Debug.Log("¡BANDERILLA ACTIVADA!");
        }
    }
}