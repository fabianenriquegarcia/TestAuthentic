using UnityEngine;

public class ControladorSonidoMotor : MonoBehaviour
{
    [Header("Configuración de Audio")]
    public AudioSource audioSourceMotor;

    [Header("Parámetros de Pitch")]
    public float pitchMinimo = 0.3f; // Tu pitch deseado al estar detenido (ralentí)
    public float pitchMaximo = 0.9f;
    public float velocidadTransicion = 1f;

    private float pitchObjetivo;

    void Start()
    {
        if (audioSourceMotor == null)
            audioSourceMotor = GetComponent<AudioSource>();

        // 1. Forzamos el pitch inicial para evitar la bajada brusca al arrancar
        audioSourceMotor.pitch = pitchMinimo;

        // 2. Definimos que el objetivo inicial también sea el mínimo
        pitchObjetivo = pitchMinimo;
    }

    void Update()
    {
        float entradaAceleracion = Input.GetAxis("Vertical");

        if (entradaAceleracion > 0)
        {
            pitchObjetivo = Mathf.Lerp(pitchMinimo, pitchMaximo, entradaAceleracion);
        }
        else
        {
            pitchObjetivo = pitchMinimo;
        }

        audioSourceMotor.pitch = Mathf.Lerp(audioSourceMotor.pitch, pitchObjetivo, Time.deltaTime * velocidadTransicion);
    }
}