using System.Collections;
using UnityEngine;

public class BauObjetivo : MonoBehaviour
{
    [Header("Modelos do Baú")]
    public GameObject bauFechado;
    public GameObject bauAberto;

    [Header("UI e Conclusão")]
    public GameObject avisoTeclaUI;
    public GameObject botaoAbrirUI;
    public GameObject textoHudUI;
    public GameObject painelFinal;

    [Header("Fade de Ecrã")]
    public Animator animadorFade;
    public string triggerFade = "FadeOut";
    public float duracaoFade = 1f;

    [Header("Bloqueio do Jogador")]
    public MonoBehaviour scriptMovimentoJogador;

    [Header("Temporização")]
    public float atrasoPainelFinal = 1.5f;
    public float intervaloPiscar = 0.5f;

    private bool jaInteragiu;
    private Coroutine corrotinaPiscar;

    private void Awake()
    {
        DefinirAtivo(bauFechado, true);
        DefinirAtivo(bauAberto, false);
        DefinirAtivo(avisoTeclaUI, false);
        DefinirAtivo(botaoAbrirUI, false);
        DefinirAtivo(textoHudUI, true);
        DefinirAtivo(painelFinal, false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || jaInteragiu) return;

        DefinirAtivo(botaoAbrirUI, true);
        IniciarPiscarAviso();
        DefinirCursor(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player") || jaInteragiu) return;

        DefinirAtivo(botaoAbrirUI, false);
        PararPiscarAviso();
        DefinirCursor(false);
    }

    public void AbrirBau()
    {
        if (jaInteragiu) return;
        jaInteragiu = true;

        PararPiscarAviso();
        DefinirAtivo(bauFechado, false);
        DefinirAtivo(bauAberto, true);
        DefinirAtivo(botaoAbrirUI, false);
        DefinirAtivo(textoHudUI, false);

        if (scriptMovimentoJogador != null)
        {
            scriptMovimentoJogador.enabled = false;
        }

        StartCoroutine(SequenciaFinal());
    }

    private IEnumerator SequenciaFinal()
    {
        yield return new WaitForSeconds(Mathf.Max(0f, atrasoPainelFinal));

        if (animadorFade != null && !string.IsNullOrEmpty(triggerFade))
        {
            animadorFade.SetTrigger(triggerFade);
            yield return new WaitForSeconds(Mathf.Max(0f, duracaoFade));
        }

        DefinirAtivo(painelFinal, true);
        DefinirCursor(true);
    }

    private IEnumerator PiscarAviso()
    {
        float intervaloSeguro = Mathf.Max(0.05f, intervaloPiscar);

        while (!jaInteragiu && avisoTeclaUI != null)
        {
            avisoTeclaUI.SetActive(!avisoTeclaUI.activeSelf);
            yield return new WaitForSeconds(intervaloSeguro);
        }
    }

    private void IniciarPiscarAviso()
    {
        if (avisoTeclaUI == null || corrotinaPiscar != null) return;
        corrotinaPiscar = StartCoroutine(PiscarAviso());
    }

    private void PararPiscarAviso()
    {
        if (corrotinaPiscar != null)
        {
            StopCoroutine(corrotinaPiscar);
            corrotinaPiscar = null;
        }

        DefinirAtivo(avisoTeclaUI, false);
    }

    private void DefinirAtivo(GameObject objeto, bool ativo)
    {
        if (objeto != null && objeto.activeSelf != ativo)
        {
            objeto.SetActive(ativo);
        }
    }

    private void DefinirCursor(bool visivel)
    {
        Cursor.lockState = visivel ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = visivel;
    }
}
