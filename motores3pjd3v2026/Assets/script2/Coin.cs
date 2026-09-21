using UnityEngine;

public class Coin : MonoBehaviour
{
    
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Algo encostou na moeda: " + other.name);

        if (!other.CompareTag("Player"))
            return;

        PlayerCoins playerCoins = other.GetComponent<PlayerCoins>();

        if (playerCoins == null)
        {
            Debug.LogWarning(
                "O Player não possui o componente PlayerCoins!"
            );

            return;
        }

        // Precisamos descobrir o número do jogador
        int playerNumber = playerCoins.PlayerNumber;

        Debug.Log(
            "Player " + playerNumber + " pegou a moeda!"
        );

        PlayerObserverManager.NotifyCoinCollected(playerNumber);

        Destroy(gameObject);
    }
}