using TMPro;
using UnityEngine;

public class CoinUI : MonoBehaviour
{
    [Header("Configuração")]
    [SerializeField] private int playerNumber = 1;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI coinText;

    private void OnEnable()
    {
        PlayerObserverManager.OnCoinsChanged += UpdateCoins;
    }

    private void OnDisable()
    {
        PlayerObserverManager.OnCoinsChanged -= UpdateCoins;
    }

    private void Start()
    {
        coinText.text = "Moedas: 0";
    }

    private void UpdateCoins(int collectedPlayer, int amount)
    {
        // Ignora as moedas do outro jogador
        if (collectedPlayer != playerNumber)
            return;

        Debug.Log(
            "UI Player " + playerNumber +
            " recebeu: " + amount
        );

        coinText.text = "Moedas: " + amount;
    }
}