using UnityEngine;

public class PlacaPresion : MonoBehaviour
{
    [SerializeField] private GameObject puerta;
    [SerializeField] private Material materialActivado;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Jugador") || puerta == null || !puerta.activeSelf)
        {
            return;
        }

        puerta.SetActive(false);
        GetComponent<Renderer>().sharedMaterial = materialActivado;
    }
}