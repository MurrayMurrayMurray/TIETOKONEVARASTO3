using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Player vastaa pelaajan toiminnasta (liikkuminen, hyökkäys).
/// </summary>
public class Player : MonoBehaviour
{
    private Health health;

    void Awake()
    {
        // Hae Health-komponentti
        health = GetComponent<Health>();
    }

    private void Start()
    {
        if (health == null)
        {
            Debug.LogError("Health-komponentti puuttuu");
            return;
        }

        // Ladataan tallennettu terveys (päivittää samalla UI-tekstin)
        Load();
    }

    private void Update()
    {
        // T-näppäin vähentää terveyttä
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            TakeDamage(1);
        }

        // H-näppäin lisää terveyttä
        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            Heal(1);
        }

        // S-näppäin tallentaa nykyisen terveyden JSON-tiedostoon
        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            Save();
        }
    }

    public void TakeDamage(int amount)
    {
        health.Modify(-amount);
    }

    public void Heal(int amount)
    {
        health.Modify(amount);
    }

    // Tallennetaan pelihahmon tilatiedot JSON-tiedostoksi
    public void Save()
    {
        Debug.Log("Testi: JSON-tallennus käynnissä");

        // Luodaan PlayerData-olio
        PlayerData playerData = new PlayerData(this);

        string json = JsonUtility.ToJson(playerData);

        File.WriteAllText($"{Application.dataPath}/playerData.json", json);
    }

    // Ladataan pelihahmon tilatiedot JSON-tiedostosta
    public void Load()
    {
        string path = $"{Application.dataPath}/playerData.json";

        // Jos tiedostoa ei ole vielä olemassa, luodaan se nyt automaattisesti
        if (!File.Exists(path))
        {
            Debug.Log("Tallennustiedostoa ei löytynyt, luodaan uusi tiedosto.");
            Save();
            return;
        }

        Debug.Log("Testi: JSON-lataus käynnissä");

        // Ladataan playerData.json-tiedoston sisältö
        string json = File.ReadAllText(path);

        // Muutetaan JSON-tiedosto PlayerData-olioksi
        PlayerData playerData = JsonUtility.FromJson<PlayerData>(json);

        // Päivitetään terveys (ja UI-teksti CurrentHealth-ominaisuuden kautta)
        health.CurrentHealth = playerData.health;
    }
}