using UnityEngine;

public class SavePoint : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Haetaan Player-komponentti törmäävästä objektista
        Player player = other.GetComponent<Player>();

        // Jos osuja on pelaaja, kutsutaan Save()-metodia
        if (player != null)
        {
            player.Save();
        }
    }
}