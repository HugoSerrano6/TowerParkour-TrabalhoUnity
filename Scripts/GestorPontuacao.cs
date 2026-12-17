using UnityEngine;
using TMPro;

public class GestorPontuacao : MonoBehaviour
{
    public static GestorPontuacao instancia;

    [Header("UI de Pontuação")]
    public TMP_Text textoPontuacaoHUD;
    public TMP_Text textoPontuacaoFinal;
    public string prefixoHUD = "Pontos: ";
    public string prefixoFinal = "Pontuação Final: ";

    public int Pontos { get; private set; }

    private void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        AtualizarUI();
    }

    public void AdicionarPontos(int valor)
    {
        Pontos += valor;
        AtualizarUI();
    }

    public void AtualizarUI()
    {
        if (textoPontuacaoHUD != null)
        {
            textoPontuacaoHUD.text = prefixoHUD + Pontos;
        }

        if (textoPontuacaoFinal != null)
        {
            textoPontuacaoFinal.text = prefixoFinal + Pontos;
        }
    }
}