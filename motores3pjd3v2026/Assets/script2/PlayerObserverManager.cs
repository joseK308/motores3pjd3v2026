using System;

public static class PlayerObserverManager
{
    // MOEDAS
    public static Action<int> OnCoinCollected;
    public static Action<int, int> OnCoinsChanged;
    public static Action<int> OnStarCollected;
    public static Action<int, int> OnStarsChanged;

    public static void NotifyStarCollected(int playerNumber)
    {
        OnStarCollected?.Invoke(playerNumber);
    }

    public static void NotifyStarsChanged(
        int playerNumber,
        int amount)
    {
        OnStarsChanged?.Invoke(playerNumber, amount);
    }

    // FIM DA PARTIDA
    public static Action<int, int, int> OnGameEnded;

    public static void NotifyCoinCollected(int playerNumber)
    {
        OnCoinCollected?.Invoke(playerNumber);
    }

    public static void NotifyCoinsChanged(int playerNumber, int amount)
    {
        OnCoinsChanged?.Invoke(playerNumber, amount);
    }

    public static void NotifyGameEnded(
        int player1Coins,
        int player2Coins,
        int winner)
    {
        OnGameEnded?.Invoke(
            player1Coins,
            player2Coins,
            winner
        );
    }
}