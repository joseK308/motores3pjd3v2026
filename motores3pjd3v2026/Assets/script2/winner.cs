using TMPro;
using UnityEngine;

public class WinnerUI : MonoBehaviour
{
    [SerializeField] private GameObject winnerPanel;
    [SerializeField] private TextMeshProUGUI winnerText;

    private void OnEnable()
    {
        PlayerObserverManager.OnGameEnded += ShowWinner;
    }

    private void OnDisable()
    {
        PlayerObserverManager.OnGameEnded -= ShowWinner;
    }

    private void Start()
    {
        winnerPanel.SetActive(false);
    }

    private void ShowWinner(
        int player1Stars,
        int player2Stars,
        int winner)
    {
        winnerPanel.SetActive(true);

        if (winner == 1)
        {
            winnerText.text =
                "PLAYER 1 VENCEU!\n\n" +
                "Player 1: " + player1Stars + " estrelas\n" +
                "Player 2: " + player2Stars + " estrelas";
        }
        else if (winner == 2)
        {
            winnerText.text =
                "PLAYER 2 VENCEU!\n\n" +
                "Player 1: " + player1Stars + " estrelas\n" +
                "Player 2: " + player2Stars + " estrelas";
        }
        else
        {
            winnerText.text =
                "EMPATE!\n\n" +
                "Player 1: " + player1Stars + " estrelas\n" +
                "Player 2: " + player2Stars + " estrelas";
        }
    }
}