using UnityEngine;

public class ScoreObject : MonoBehaviour
{
    [SerializeField] private int points = 50;

    // Antaa pisteitä, jos pelaaja osuu objektiin (3D)
    private void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            player.AddScore(points);
        }
    }

    // Antaa pisteitä, jos pelaaja osuu objektiin (2D)
    private void OnTriggerEnter2D(Collider2D other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            player.AddScore(points);
        }
    }

    // Antaa pisteitä, kun objektia klikataan hiirellä pelin aikana
    private void OnMouseDown()
    {
        Player player = FindFirstObjectByType<Player>();
        if (player != null)
        {
            player.AddScore(points);
        }
    }
}