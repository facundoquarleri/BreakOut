using UnityEngine;

public class Bloque : MonoBehaviour
{
    public int Resistencia = 1;


    private void Update()
    {
        if (Resistencia <= 0)
        {
            Destroy(this.gameObject);
        }
    }
    public virtual void RebotarBola()
    {

    }


}
