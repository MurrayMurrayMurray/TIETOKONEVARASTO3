using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    // Referenssi TMP_Dropdown-komponenttiin hyppynäppäimen valitsemiseksi
    [SerializeField] TMP_Dropdown jumpKeyInput;

    // Referenssi Slider-komponenttiin äänenvoimakkuuden säätämiseksi
    [SerializeField] Slider volumeSlider;

    // Referenssi Slider-komponenttiin hiiren herkkyyden säätämiseksi
    [SerializeField] Slider sensitivitySlider;

    // Referenssi TMP_Dropdown-komponenttiin grafiikka-asetusten säätämiseksi
    public TMP_Dropdown graphicsDropdown;

    // Julkiset muuttujat, joita pelaajaskripti voi lukea suoraan
    public static KeyCode CurrentJumpKey { get; private set; } = KeyCode.Space;
    public static float CurrentSensitivity { get; private set; } = 1.0f;

    private void Start()
    {
        // Lataa asetukset PlayerPrefseistä
        jumpKeyInput.value = PlayerPrefs.GetInt("JumpKey", 0);
        volumeSlider.value = PlayerPrefs.GetFloat("Volume", 0.5f);
        sensitivitySlider.value = PlayerPrefs.GetFloat("Sensitivity", 1.0f);
        graphicsDropdown.value = PlayerPrefs.GetInt("Graphics", 1);

        // Ottaa ladatut asetukset heti käyttöön pelissä
        ApplySettings();
    }

    public void SaveSettings()
    {
        // Tallentaa asetukset PlayerPrefsiin
        PlayerPrefs.SetInt("JumpKey", jumpKeyInput.value);
        PlayerPrefs.SetFloat("Volume", volumeSlider.value);
        PlayerPrefs.SetFloat("Sensitivity", sensitivitySlider.value);
        PlayerPrefs.SetInt("Graphics", graphicsDropdown.value);

        PlayerPrefs.Save();

        // Ottaa tallennetut asetukset käyttöön
        ApplySettings();
    }

    public void ResetSettings()
    {
        // Poistaa kaikki tallennetut PlayerPrefs-arvot
        PlayerPrefs.DeleteAll();

        // Resetoi UI-komponentit oletusarvoihin
        jumpKeyInput.value = 0;
        volumeSlider.value = 0.5f;
        sensitivitySlider.value = 1.0f;
        graphicsDropdown.value = 1;

        // Ottaa oletusasetukset käyttöön
        ApplySettings();
    }

    private void ApplySettings()
    {
        // 1. Asettaa pelin yleisen äänenvoimakkuuden
        AudioListener.volume = volumeSlider.value;

        // 2. Asettaa grafiikkatason (vaatii että Dropdownin vaihtoehdot vastaavat Project Settings -> Quality -tasoja)
        QualitySettings.SetQualityLevel(graphicsDropdown.value);

        // 3. Tallentaa hiiren herkkyyden muiden skriptien luettavaksi
        CurrentSensitivity = sensitivitySlider.value;

        // 4. Muuttaa dropdownin valinnan oikeaksi näppäimeksi (muokkaa vastaamaan omia vaihtoehtojasi)
        switch (jumpKeyInput.value)
        {
            case 0:
                CurrentJumpKey = KeyCode.Space;
                break;
            case 1:
                CurrentJumpKey = KeyCode.W;
                break;
            case 2:
                CurrentJumpKey = KeyCode.UpArrow;
                break;
        }
    }
}