using UnityEngine;
using TMPro;

public class Score : MonoBehaviour
{
    public int golsAzul = 0;
    public int golsVermelho = 0;

    public Rigidbody2D puck;
    public Rigidbody2D jogadorVermelho;
    public Rigidbody2D jogadorAzul;

    private Vector2 posicaoInicialPuck;
    private Vector2 posicaoInicialVermelho;
    private Vector2 posicaoInicialAzul;

    private TMP_Text textoReds;
    private TMP_Text textoBlues;

    void Start()
    {
        // Guarda as posições iniciais
        posicaoInicialPuck = puck.position;
        posicaoInicialVermelho = jogadorVermelho.position;
        posicaoInicialAzul = jogadorAzul.position;

        // Cria o placar visual
        CriarPlacar();

        AtualizarPlacar();
    }

    void CriarPlacar()
    {
        GameObject canvasObj = GameObject.Find("Canvas");

        if (canvasObj == null)
        {
            Debug.LogError("Canvas não encontrado!");
            return;
        }

        Canvas canvas = canvasObj.GetComponent<Canvas>();

        // -------------------------
        // TEXTO REDS
        // -------------------------

        GameObject redsObj = new GameObject("NumeroReds");

        redsObj.transform.SetParent(canvas.transform, false);

        textoReds = redsObj.AddComponent<TextMeshProUGUI>();

        textoReds.text = "00";
        textoReds.fontSize = 60;
        textoReds.alignment = TextAlignmentOptions.Center;
        textoReds.color = Color.red;

        RectTransform redsRect = textoReds.GetComponent<RectTransform>();

        redsRect.anchorMin = new Vector2(0, 1);
        redsRect.anchorMax = new Vector2(0, 1);

        redsRect.pivot = new Vector2(0.5f, 0.5f);

        redsRect.sizeDelta = new Vector2(180, 100);

        // posição inicial do número REDS
        redsRect.anchoredPosition = new Vector2(1530, -100);


        // -------------------------
        // TEXTO BLUES
        // -------------------------

        GameObject bluesObj = new GameObject("NumeroBlues");

        bluesObj.transform.SetParent(canvas.transform, false);

        textoBlues = bluesObj.AddComponent<TextMeshProUGUI>();

        textoBlues.text = "00";
        textoBlues.fontSize = 60;
        textoBlues.alignment = TextAlignmentOptions.Center;
        textoBlues.color = Color.blue;

        RectTransform bluesRect = textoBlues.GetComponent<RectTransform>();

        bluesRect.anchorMin = new Vector2(0, 1);
        bluesRect.anchorMax = new Vector2(0, 1);

        bluesRect.pivot = new Vector2(0.5f, 0.5f);

        bluesRect.sizeDelta = new Vector2(180, 100);

      
        bluesRect.anchoredPosition = new Vector2(1800, -100);
    }


    public void GolAzul()
    {
        golsAzul++;

        AtualizarPlacar();
        ReiniciarJogo();
    }


    public void GolVermelho()
    {
        golsVermelho++;

        AtualizarPlacar();
        ReiniciarJogo();
    }


    void AtualizarPlacar()
    {
        if (textoReds != null)
            textoReds.text = golsVermelho.ToString("00");

        if (textoBlues != null)
            textoBlues.text = golsAzul.ToString("00");
    }


    void ReiniciarJogo()
    {
        // Para tudo antes de reposicionar
        puck.linearVelocity = Vector2.zero;
        puck.angularVelocity = 0f;

        jogadorVermelho.linearVelocity = Vector2.zero;
        jogadorVermelho.angularVelocity = 0f;

        jogadorAzul.linearVelocity = Vector2.zero;
        jogadorAzul.angularVelocity = 0f;


        // Volta todos para suas posições iniciais
        puck.position = posicaoInicialPuck;
        jogadorVermelho.position = posicaoInicialVermelho;
        jogadorAzul.position = posicaoInicialAzul;
    }
}