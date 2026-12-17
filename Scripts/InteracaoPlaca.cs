using TMPro;
using UnityEngine;

public class InteracaoRaycast : MonoBehaviour
{
    [Header("Configuração do Raycast")]
    public Transform camaraJogador;
    public float distanciaMaxima = 4f;
    public string tagAlvo = "Interagivel";
    public KeyCode teclaInteracao = KeyCode.E;
    public LayerMask camadasDetetaveis = ~0;

    [Header("Interface (UI)")]
    public TextMeshProUGUI textoAvisoRaycast;
    public GameObject painelCriadores;

    private Transform objetoAtual;

    private void Start()
    {
        if (camaraJogador == null && Camera.main != null)
        {
            camaraJogador = Camera.main.transform;
        }

        EsconderAviso();

        if (painelCriadores != null)
        {
            painelCriadores.SetActive(false);
        }
    }

    private void Update()
    {
        if (camaraJogador == null) return;

        if (painelCriadores != null && painelCriadores.activeSelf)
        {
            bool afastou = objetoAtual != null && Vector3.Distance(camaraJogador.position, objetoAtual.position) > distanciaMaxima + 1.5f;

            if (Input.GetKeyDown(teclaInteracao) || Input.GetKeyDown(KeyCode.Escape) || afastou)
            {
                FecharPainel();
            }
            return;
        }

        if (!string.IsNullOrEmpty(tagAlvo) &&
            Physics.Raycast(camaraJogador.position, camaraJogador.forward, out RaycastHit hit, distanciaMaxima, camadasDetetaveis, QueryTriggerInteraction.Ignore) &&
            hit.collider.CompareTag(tagAlvo))
        {
            MostrarAviso($"[{teclaInteracao}] Ver Criadores ({hit.distance:F1} m)");

            if (Input.GetKeyDown(teclaInteracao))
            {
                AbrirPainel(hit.collider.transform);
            }
        }
        else
        {
            EsconderAviso();
        }
    }

    private void MostrarAviso(string mensagem)
    {
        if (textoAvisoRaycast == null) return;

        if (!textoAvisoRaycast.gameObject.activeSelf)
        {
            textoAvisoRaycast.gameObject.SetActive(true);
        }

        textoAvisoRaycast.text = mensagem;
    }

    private void EsconderAviso()
    {
        if (textoAvisoRaycast != null && textoAvisoRaycast.gameObject.activeSelf)
        {
            textoAvisoRaycast.gameObject.SetActive(false);
        }
    }

    private void AbrirPainel(Transform alvo)
    {
        objetoAtual = alvo;

        if (painelCriadores != null)
        {
            painelCriadores.SetActive(true);
        }

        EsconderAviso();
    }

    private void FecharPainel()
    {
        if (painelCriadores != null)
        {
            painelCriadores.SetActive(false);
        }

        objetoAtual = null;
    }
}
