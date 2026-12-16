[System.Serializable]
public class PlayerData
{
    // Talletettavat tilatiedot
    public int health;
    public int score;

    // Konstruktori, joka alustaa muuttujat
    public PlayerData(Player player)
    {
        // Pyydä Player luokalta pelaajan terveys ja pisteet ja tallenna ne muuttujiin
        health = player.GetComponent<Health>().CurrentHealth;
        score = player.Score;
    }
}