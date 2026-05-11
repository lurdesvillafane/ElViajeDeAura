using UnityEngine;

public class Parallax : MonoBehaviour
{
    private float length, startpos;
    public GameObject cam; // Aquí asignaremos la cámara principal
    public float parallaxEffect; // Qué tanto se mueve (0 a 1)

    void Start()
    {
        startpos = transform.position.x;
        // Obtenemos el ancho de la imagen para que se repita
        length = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    void FixedUpdate()
    {
        float temp = (cam.transform.position.x * (1 - parallaxEffect));
        float dist = (cam.transform.position.x * parallaxEffect);
        transform.position = new Vector3(startpos + dist, transform.position.y, transform.position.z);

        if (temp > startpos + length) startpos += length;
         else if (temp < startpos - length) startpos -= length;
    }
}