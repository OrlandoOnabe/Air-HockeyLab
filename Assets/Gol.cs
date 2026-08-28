using UnityEngine;

public class Gol : MonoBehaviour
{
  
    public bool pontoParaAzul;

    public Score score;

    void OnTriggerEnter2D(Collider2D coll)
    {
        if (!coll.CompareTag("Puck"))
            return;

        if (pontoParaAzul)
        {
            score.GolVermelho();
        }
        else
        {
            score.GolAzul();
        }
    }
}