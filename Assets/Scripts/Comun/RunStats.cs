using System;

// Guarda los resultados de la partida. Responsable: equipo Pocket Quest.
[Serializable]
public struct RunStats
{
    public int Coins { get; private set; }
    public int EnemiesDefeated { get; private set; }
    public int LivesLost { get; private set; }
    public float PlaySeconds { get; private set; }

    public RunStats(int coins, int enemiesDefeated, int livesLost, float playSeconds)
    {
        Coins = coins;
        EnemiesDefeated = enemiesDefeated;
        LivesLost = livesLost;
        PlaySeconds = playSeconds;
    }
}
