using UnityEngine;
using UnityEngine.InputSystem;

public class Bola: MonoBehaviour
{
    public float Velocidad = 5;
    public Rigidbody Rebote;
    public Vector3 Direccion = new Vector3(1,1,0);


    void Start()
    {
        Rebote = GetComponent<Rigidbody>();

        Rebote.linearVelocity = Direccion * Velocidad;

    }
}
