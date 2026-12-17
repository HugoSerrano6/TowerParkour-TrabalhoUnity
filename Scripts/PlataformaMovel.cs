using UnityEngine;

public class PlataformaMovel : MonoBehaviour
{
    [Header("Configuração do Movimento")]
    public Vector3 direcao = new Vector3(1, 0, 0); // (1,0,0) = lados | (0,1,0) = cima/baixo | (0,0,1) = frente/trás
    public float distancia = 2f;
    public float velocidade = 2f;

    private Vector3 posicaoInicial;

    void Start()
    {
        posicaoInicial = transform.position;
    }

    void Update()
    {
        float deslocamento = Mathf.Sin(Time.time * velocidade) * distancia;
        transform.position = posicaoInicial + direcao.normalized * deslocamento;
    }
}