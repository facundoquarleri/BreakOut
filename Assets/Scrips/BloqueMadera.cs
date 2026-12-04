using UnityEngine;

public class BloqueMadera : Bloque
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Resistencia = 3;

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public override void RebotarBola()
    {
        base.RebotarBola();
    }
}
