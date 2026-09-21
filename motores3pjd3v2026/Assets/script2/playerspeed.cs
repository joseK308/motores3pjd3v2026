using UnityEngine;

public class PlayerSpeed : MonoBehaviour
{
    [Header("Configuração")]
    [SerializeField] private int playerNumber = 1;

    [SerializeField] private float velocidadeInicial = 2f;

    [SerializeField] private float aumentoPorMoeda = 0.5f;

    private float velocidadeAtual;

    public float VelocidadeAtual => velocidadeAtual;

    private void Awake()
    {
        velocidadeAtual = velocidadeInicial;
    }

    private void OnEnable()
    {
        PlayerObserverManager.OnCoinCollected += IncreaseSpeed;
    }

    private void OnDisable()
    {
        PlayerObserverManager.OnCoinCollected -= IncreaseSpeed;
    }

    private void IncreaseSpeed(int collectedPlayer)
    {
        if (collectedPlayer != playerNumber)
            return;

        velocidadeAtual += aumentoPorMoeda;

        Debug.Log(
            "Player " + playerNumber +
            " | Velocidade aumentou para: " +
            velocidadeAtual
        );
    }
}