using UnityEngine;

public class BloqueSlime :  Bloque
{
    public Rigidbody Reduccionvelocidad;
   


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        

    }

   

    public override void RebotarBola()
    {
        base.RebotarBola();
        Reduccionvelocidad.linearVelocity *= 0.5f;
    }
}
