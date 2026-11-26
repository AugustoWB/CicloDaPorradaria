using System.Collections.Generic;
using UnityEngine;

// esse código pega qual o hud de cada player

public class HUDManager : MonoBehaviour
{
    public static HUDManager Instance { get; private set; }

    [Header("Arraste aqui na ordem: 0 = Player 1, 1 = Player 2")]
    public List<PlayerHUDController> playerHUDs = new List<PlayerHUDController>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Entrega o HUD exato para o índice do jogador (0 para P1, 1 para P2)
    public PlayerHUDController GetHUDForPlayer(int playerIndex)
    {
        if (playerIndex >= 0 && playerIndex < playerHUDs.Count)
        {
            playerHUDs[playerIndex].gameObject.SetActive(true);
            return playerHUDs[playerIndex];
        }
        return null;
    }
}