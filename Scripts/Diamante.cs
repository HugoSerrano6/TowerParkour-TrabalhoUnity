using System.Collections;
using UnityEngine;

public class Diamante : MonoBehaviour
{
    [Header("Pontuação")]
    public int valorPontos = 10;

    private bool recolhido = false;
    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (recolhido) return;

        if (other.CompareTag("Player"))
        {
            recolhido = true;

            // Adicionar pontos
            if (GestorPontuacao.instancia != null)
            {
                GestorPontuacao.instancia.AdicionarPontos(valorPontos);
            }

            // Reproduzir som de recolha
            if (audioSource != null)
            {
                audioSource.Play();
                StartCoroutine(DesativarAposSom());
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }

    private IEnumerator DesativarAposSom()
    {
        // Esconder o diamante
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            r.enabled = false;
        }

        // Desativar colisões
        foreach (Collider c in GetComponentsInChildren<Collider>())
        {
            c.enabled = false;
        }

        // Esperar que o som termine
        yield return new WaitWhile(() => audioSource.isPlaying);

        // Desativar o diamante
        gameObject.SetActive(false);
    }
}

