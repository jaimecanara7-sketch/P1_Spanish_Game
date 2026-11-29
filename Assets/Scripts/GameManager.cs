
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Vidas del jugador")]
    [SerializeField] private int vidasIniciales = 3;
    [SerializeField] private Image[] iconosCorazones;

    [Header("Pantalla final")]
    [SerializeField] private GameObject panelFinal;
    [SerializeField] private TMP_Text textoResultado;

    private int vidasActuales;
    private bool partidaTerminada;

    public int VidasActuales => vidasActuales;
    public bool PartidaTerminada => partidaTerminada;

    private void Start()
    {
        Time.timeScale = 1f;

        vidasActuales = vidasIniciales;
        partidaTerminada = false;

        panelFinal.SetActive(false);

        ActualizarCorazones();
    }

    public void PerderVida()
    {
        if (vidasActuales <= 0 || partidaTerminada)
        {
            return;
        }

        vidasActuales--;
        ActualizarCorazones();

        Debug.Log("Vidas restantes: " + vidasActuales);

        if (vidasActuales <= 0)
        {
            Derrota();
        }
    }

    public void Victoria()
    {
        FinalizarPartida("¡VICTORIA!");
    }

    public void Derrota()
    {
        FinalizarPartida("¡DERROTA!");
    }

    private void ActualizarCorazones()
    {
        for (int i = 0; i < iconosCorazones.Length; i++)
        {
            iconosCorazones[i].enabled = i < vidasActuales;
        }
    }

    private void FinalizarPartida(string mensaje)
    {
        if (partidaTerminada)
        {
            return;
        }

        partidaTerminada = true;

        textoResultado.text = mensaje;
        panelFinal.SetActive(true);

        AudioManager audioManager =
            FindFirstObjectByType<AudioManager>();

        if (audioManager != null)
        {
            audioManager.DetenerMusica();
        }

        Time.timeScale = 0f;

        Debug.Log(mensaje);
    }
}
