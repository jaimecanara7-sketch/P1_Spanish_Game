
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
        Debug.Log("Detector: " + other.name +
                  " | Tag: " + other.tag);

        if (other.CompareTag("Player") && !activada)
        {
            activada = true;

            banderilla.gravityScale = 0.5f;
            banderilla.WakeUp();

            Debug.Log("¡BANDERILLAS ACTIVADAS!");
        }
    }
}
