using System.Collections;
using UnityEngine;
using TMPro; // Change to UnityEngine.UI if using legacy Text

public class ClickerManager : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highscoreText;
    public Transform clickButtonTransform;

    [Header("Audio & Juice")]
    public AudioSource audioSource;
    public float popScale = 1.15f; // Multiplies your button's current size by 1.15x
    public float popSpeed = 12f;

    private int score = 0;
    private Coroutine popCoroutine;
    private AudioClip generatedPopSound;
    private Vector3 originalScale;

    void Start()
    {
        // Save the exact scale your button has in the scene so it never shrinks!
        if (clickButtonTransform != null)
        {
            originalScale = clickButtonTransform.localScale;
        }

        // Generate a built-in arcade "pop" sound in code
        generatedPopSound = CreatePopSound();

        // Automatically grab or add an AudioSource
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Load saved highscore on start
        int highscore = PlayerPrefs.GetInt("Highscore", 0);
        highscoreText.text = "Highscore: " + highscore;
        scoreText.text = "Score: " + score;
    }

    public void AddScore()
    {
        score++;
        scoreText.text = "Score: " + score;

        if (audioSource != null && generatedPopSound != null)
        {
            audioSource.pitch = Random.Range(0.95f, 1.1f);
            audioSource.PlayOneShot(generatedPopSound, 0.5f);
        }

        if (clickButtonTransform != null)
        {
            if (popCoroutine != null) StopCoroutine(popCoroutine);
            popCoroutine = StartCoroutine(PopButton());
        }
    }

    public void EndGame()
    {
        int highscore = PlayerPrefs.GetInt("Highscore", 0);

        if (score > highscore)
        {
            PlayerPrefs.SetInt("Highscore", score);
            PlayerPrefs.Save();
            highscoreText.text = "Highscore: " + score;
        }

        score = 0;
        scoreText.text = "Score: " + score;
    }

    private IEnumerator PopButton()
    {
        // Scale relative to originalScale instead of Vector3.one
        clickButtonTransform.localScale = originalScale * popScale;

        while (Vector3.Distance(clickButtonTransform.localScale, originalScale) > 0.001f)
        {
            clickButtonTransform.localScale = Vector3.Lerp(
                clickButtonTransform.localScale,
                originalScale,
                Time.deltaTime * popSpeed
            );
            yield return null;
        }

        clickButtonTransform.localScale = originalScale;
    }

    private AudioClip CreatePopSound()
    {
        int sampleRate = 44100;
        float duration = 0.08f;
        int sampleCount = Mathf.RoundToInt(sampleRate * duration);
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            float progress = (float)i / sampleCount;
            float frequency = Mathf.Lerp(350f, 750f, progress);
            float envelope = 1f - progress;

            samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * envelope;
        }

        AudioClip clip = AudioClip.Create("GeneratedPop", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}