using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

/// <summary>
/// Player vastaa pelaajan toiminnasta (liikkuminen, hyökkäys, pisteet).
/// </summary>
public class Player : MonoBehaviour
{
    [Header("Liikkuminen ja Kävelyhyppy")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float walkHopHeight = 0.25f; // Kuinka korkealle hahmo pomppaa kävellessä
    [SerializeField] private float walkHopSpeed = 12f;    // Kuinka nopeasti hahmo pomppaa kävellessä
    [SerializeField] private bool invertHorizontal = true; // Korjaa käänteiset A- ja D-näppäimet

    [Header("UI-elementit")]
    [SerializeField] private TextMeshProUGUI scoreText;

    private Health health;
    private float baseY;
    private float hopTimer;
    private int score = 0;

    // Ominaisuus, jolla tutkitaan ja muutetaan pisteitä
    public int Score
    {
        get => score;
        set
        {
            score = value;
            UpdateScoreText();
        }
    }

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

        // Tallennetaan hahmon lähtökorkeus (maa)
        baseY = transform.position.y;

        UpdateScoreText();

        // Ladataan tallennetut tilatiedot (päivittää samalla UI-tekstit)
        Load();
    }

    private void Update()
    {
        float moveX = 0f;
        float moveZ = 0f;

        if (Keyboard.current != null)
        {
            // Sivuttain (A / D tai Nuoli vasen / oikea)
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveX -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveX += 1f;

            // Eteen ja taakse (W / S tai Nuoli ylös / alas)
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) moveZ += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) moveZ -= 1f;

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

            // S-näppäin tallentaa nykyisen terveyden ja pisteet JSON-tiedostoon
            if (Keyboard.current.sKey.wasPressedThisFrame)
            {
                Save();
            }
        }

        // Korjataan käänteinen sivuttaissuunta
        if (invertHorizontal)
        {
            moveX = -moveX;
            moveZ = -moveZ;
        }

        Vector3 moveDirection = new Vector3(moveX, 0f, moveZ).normalized;

        // Liikutetaan hahmoa vaakatasossa (X ja Z)
        Vector3 pos = transform.position + moveDirection * moveSpeed * Time.deltaTime;

        // Pieni pomppiva "kävelyhyppy"-animaatio kun hahmo liikkuu
        if (moveDirection.sqrMagnitude > 0.01f)
        {
            hopTimer += Time.deltaTime * walkHopSpeed;
            float hopOffset = Mathf.Abs(Mathf.Sin(hopTimer)) * walkHopHeight;
            pos.y = baseY + hopOffset;
        }
        else
        {
            // Palautetaan hahmo tasaisesti takaisin maahan, kun liikkuminen loppuu
            hopTimer = 0f;
            pos.y = Mathf.Lerp(pos.y, baseY, Time.deltaTime * 15f);
        }

        transform.position = pos;
    }

    public void TakeDamage(int amount)
    {
        health.Modify(-amount);
    }

    public void Heal(int amount)
    {
        health.Modify(amount);
    }

    // Lisää pisteitä ja päivittää UI-tekstin
    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreText();
        Debug.Log("Score: " + score);
    }

    // Päivittää Score-tekstin ruudulle
    public void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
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

        // Päivitetään terveys ja pisteet (ja UI-tekstit ominaisuuksien kautta)
        health.CurrentHealth = playerData.health;
        Score = playerData.score;
    }
}