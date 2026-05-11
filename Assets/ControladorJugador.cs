using UnityEngine;

public class ControladorJugador : MonoBehaviour
{
    public float velocidadMovimiento = 5f;
    private Rigidbody2D rb;
    private Animator anim;
    private float movimientoH;

    void Start()
    {
        // Buscamos los componentes que agregamos antes en el Inspector
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Detecta flechas del teclado o A/D (devuelve un valor entre -1 y 1)
        movimientoH = Input.GetAxisRaw("Horizontal");

        // Actualizamos el parámetro "Velocidad" del Animator
        // Mathf.Abs convierte el valor en positivo (0 a 1)
        anim.SetFloat("Velocidad", Mathf.Abs(movimientoH));

        // Girar el sprite según la dirección
        GestionarOrientacion(movimientoH);
    }

    void FixedUpdate()
    {
        // Aplicamos el movimiento físico al Rigidbody
        rb.linearVelocity = new Vector2(movimientoH * velocidadMovimiento, rb.linearVelocity.y);
    }

    void GestionarOrientacion(float inputH)
    {
        // Si vamos a la derecha (positivo) escala normal, si a la izquierda (negativo) invertimos
        if (inputH > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (inputH < 0)
            transform.localScale = new Vector3(-1, 1, 1);
    }
}