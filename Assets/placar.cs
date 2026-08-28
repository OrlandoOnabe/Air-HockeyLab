using UnityEngine;
using TMPro;

public class Placar : MonoBehaviour
{
    public TMP_Text textoReds;
    public TMP_Text textoBlues;

    void Start()
    {
        Atualizar(0, 0);
    }

    public void Atualizar(int reds, int blues)
    {
        if (textoReds != null)
            textoReds.text = reds.ToString("00");

        if (textoBlues != null)
            textoBlues.text = blues.ToString("00");
    }
}