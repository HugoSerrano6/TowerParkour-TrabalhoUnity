
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using StarterAssets;

public class Temporizador : MonoBehaviour
{
    [Header("Configuração")]
    public float tempoInicial = 60f;

    [Header("Interface")]
    public TMP_Text textoTempo;
    public GameObject painelGameOver;

    [Header("Jogador")]
    public FirstPersonController controladorJogador;

    private float tempoAtual;
    private bool terminou = false;

    void Start()
    {
        tempoAtual = tempoInicial;
        painelGameOver.SetActive(false);
        AtualizarTexto();
    }

    void Update()
    {
        if (terminou) return;

        tempoAtual -= Time.deltaTime;

        if (tempoAtual <= 0)
        {
            tempoAtual = 0;
            GameOver();
        }

        AtualizarTexto();
    }

    void AtualizarTexto()
    {
        int minutos = Mathf.FloorToInt(tempoAtual / 60);
        int segundos = Mathf.FloorToInt(tempoAtual % 60);

        textoTempo.text = string.Format("{0:00}:{1:00}", minutos, segundos);
    }

    void GameOver()
    {
        terminou = true;

        if (controladorJogador != null)
            controladorJogador.enabled = false;

        painelGameOver.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;
    }

    public void VoltarAoMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuPrincipal");
    }

    public void TentarNovamente()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void PararTemporizador()
    {
        terminou = true;
    }
}
