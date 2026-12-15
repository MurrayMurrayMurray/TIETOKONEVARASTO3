using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class Settingsmanager : MonoBehaviour
{
    [SerializeField] TMP_Dropdown jumpKeyInput;
    [SerializeField] Slider volumeSlider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        jumpKeyInput.value = PlayerPrefs.GetInt("Jumpkey", 0);
        volumeSlider.value = PlayerPrefs.GetFloat("Volume", 0.5f);
    }

    public void SaveSettings()
    {
        PlayerPrefs.SetInt("Jumpkey", jumpKeyInput.value);
        PlayerPrefs.SetFloat("Volume", volumeSlider.value);
        PlayerPrefs.Save();
    }

    // Update is called once per frame
    void Update()
    {

    }
}