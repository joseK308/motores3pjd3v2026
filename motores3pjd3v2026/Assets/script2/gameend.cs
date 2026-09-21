using UnityEngine;

public class GameEnd : MonoBehaviour
{
    private bool gameEnded = false;

    private void OnTriggerEnter(Collider other)
    {
        if (gameEnded)
            return;

        if (!other.CompareTag("Player"))
            return;

        gameEnded = true;

        EndGame();
    }

    private void EndGame()
    {
        PlayerCoins[] players =
            FindObjectsByType<PlayerCoins>(
                FindObjectsSortMode.None
            );

        int player1Coins = 0;
        int player2Coins = 0;

        foreach (PlayerCoins player in players)
        {
            PlayerIdentity identity =
                player.GetComponent<PlayerIdentity>();

            if (identity == null)
                continue;

            if (identity.PlayerNumber == 1)
            {
                player1Coins = player.Coins;
            }
            else if (identity.PlayerNumber == 2)
            {
                player2Coins = player.Coins;
            }
        }

        int winner;

        if (player1Coins > player2Coins)
        {
            winner = 1;
        }
        else if (player2Coins > player1Coins)
        {
            winner = 2;
        }
        else
        {
            winner = 0;
        }

        Debug.Log(
            "FIM DA PARTIDA! " +
            "Player 1: " + player1Coins +
            " | Player 2: " + player2Coins
        );

        if (winner == 1)
        {
            Debug.Log("PLAYER 1 VENCEU!");
        }
        else if (winner == 2)
        {
            Debug.Log("PLAYER 2 VENCEU!");
        }
        else
        {
            Debug.Log("EMPATE!");
        }

        // AVISA A GUI PELO OBSERVER
        PlayerObserverManager.NotifyGameEnded(
            player1Coins,
            player2Coins,
            winner
        );
    }
}