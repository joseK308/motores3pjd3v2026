using UnityEngine;

public class PlayerIdentity : MonoBehaviour
{
    [Header("Identificação do jogador")]
    [SerializeField] private int playerNumber = 1;

    public int PlayerNumber => playerNumber;
}