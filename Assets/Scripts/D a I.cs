using UnityEngine;

public class DaI : MonoBehaviour
{
    [Header("Rango de movimiento")]
    public float limiteIzquierda = -5f;
    public float limiteDerecha = 5f;

    [Header("Velocidad")]
    public float velocidad = 2f;

    private int direccion = -1; // -1 = izquierda, 1 = derecha

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Mover el objeto en el eje X
        transform.Translate(Vector3.right * direccion * velocidad * Time.deltaTime);

        // Si llega al límite izquierdo, regresa a la derecha
        if (transform.position.x <= limiteIzquierda)
        {
            direccion = 1;
        }

        // Si llega al límite derecho, va a la izquierda
        if (transform.position.x >= limiteDerecha)
        {
            direccion = -1;
        }
    }
}
