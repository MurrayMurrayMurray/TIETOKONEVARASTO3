using UnityEngine;
using TMPro;

/// <summary>
/// Health vastaa vain el‰m‰n m‰‰r‰st‰ ja sen n‰ytt‰misest‰ ruudulla.
/// </summary>
public class Health : MonoBehaviour
{
    // maksimi el‰m‰, voi vaihtaa editorin kautta
    [SerializeField] private int maxHealth = 100;

    // viittaus UI-tekstilaatikkoon
    [SerializeField] private TextMeshProUGUI healthText;

    // t‰m‰nhetkinen el‰m‰
    private int currentHealth;

    // Ominaisuus, jonka avulla voit tutkia ja muuttaa nykyist‰ terveytt‰
    public int CurrentHealth
    {
        get => currentHealth;
        set
        {
            currentHealth = Mathf.Clamp(value, 0, maxHealth);
            UpdateHealthText();
        }
    }

    void Awake()
    {
        currentHealth = maxHealth;
    }

    private void Start()
    {
        UpdateHealthText();
    }

    /// <summary>
    /// positiivinen arvo --> parantaa
    /// negatiivinen arvo --> tekee vahinkoa
    /// </summary>
    public void Modify(int amount)
    {
        // Kasvattaa tai v‰hent‰‰ terveytt‰
        currentHealth += amount;

        // Mathf.Clamp est‰‰ arvon menemisen alle 0 tai yli maksimin
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        // P‰ivitet‰‰n teksti ruudulle
        UpdateHealthText();

        // Testitulostus
        Debug.Log("Health: " + currentHealth);
    }

    // P‰ivitt‰‰ HP-tekstin UI-elementtiin
    public void UpdateHealthText()
    {
        if (healthText != null)
        {
            healthText.text = "HP: " + currentHealth;
        }
    }
}