using UnityEngine;

public class BloqueGoma : Bloque
{
    public Rigidbody Aceleracion;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public override void RebotarBola()
    {
        base.RebotarBola();
        Aceleracion.linearVelocity *= 1.25f;

    }
}
