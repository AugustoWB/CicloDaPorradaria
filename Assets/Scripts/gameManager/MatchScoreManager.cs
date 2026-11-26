using System.Collections.Generic;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MatchScoreManager : MonoBehaviour
{
    public static MatchScoreManager Instance { get; private set; }

    // Lista com todos os players ativos na partida (1 ou 2)
    private List<playerSM> players = new List<playerSM>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Cada player se registra aqui no Start()
    public void RegisterPlayer(playerSM player)
    {
        if (!players.Contains(player))
        {
            players.Add(player);
            RecalculateLeadership();
        }
    }

    // Chame este método sempre que qualquer player matar alguém, morrer ou bater um combo
    public void RecalculateLeadership()
    {
        if (players.Count == 0) return;

        int highestKills = 0;
        int lowestDeaths = int.MaxValue;
        int highestCombo = 0;

        // 1. Descobre os recordes atuais da partida
        foreach (var p in players)
        {
            if (p.kills > highestKills) highestKills = p.kills;
            if (p.deaths < lowestDeaths) lowestDeaths = p.deaths;
            if (p.maxCombo > highestCombo) highestCombo = p.maxCombo;
        }

        // 2. Atualiza as coroas no HUD de cada player
        foreach (var p in players)
        {
            if (p.hud == null) continue;

            // Só ganha a coroa de Abates ou Combo se tiver feito pelo menos 1
            bool leadsKills = (highestKills > 0 && p.kills == highestKills);
            bool leadsCombo = (highestCombo > 0 && p.maxCombo == highestCombo);
            
            // Na coroa de mortes, quem tiver menos mortes lidera (em caso de empate, ambos exibem ou você pode exigir players.Count > 1)
            bool leadsDeaths = (p.deaths == lowestDeaths);

            p.hud.UpdateLeadershipCrowns(leadsKills, leadsDeaths, leadsCombo);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene("testRoom");
        }
    }
}