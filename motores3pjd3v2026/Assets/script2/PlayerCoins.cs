using UnityEngine;

public class PlayerCoins : MonoBehaviour
{
    [Header("Configuração do jogador")]
    [SerializeField] private int playerNumber = 1;
    public int PlayerNumber => playerNumber;
    private int coins = 0;

    public int Coins => coins;

    private void OnEnable()
    {
        PlayerObserverManager.OnCoinCollected += AddCoin;
    }

    private void OnDisable()
    {
        PlayerObserverManager.OnCoinCollected -= AddCoin;
    }

    private void AddCoin(int collectedPlayer)
    {
        // Se não foi este jogador que pegou a moeda, ignora
        if (collectedPlayer != playerNumber)
            return;

        coins++;

        Debug.Log("Player " + playerNumber +
                  " - Moedas: " + coins);

        PlayerObserverManager.NotifyCoinsChanged(
            playerNumber,
            coins
        );
    }
}