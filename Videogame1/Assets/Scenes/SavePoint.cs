using UnityEngine;

public class SavePoint : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Check if anything enters the trigger at all
        Debug.Log("Something entered the save point: " + other.name);

        Player player = other.GetComponent<Player>();

        if (player != null)
        {
            player.Save();
            Debug.Log("SavePoint activated! Game saved for: " + other.name);
        }
    }
}