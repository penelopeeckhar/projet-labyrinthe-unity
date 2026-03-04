using UnityEngine;
using TMPro;  // Nécessaire pour utiliser TextMeshProUGUI

public class TargetZone : MonoBehaviour
{
    public TextMeshProUGUI winText;  // 🔹 référence au texte "You Win!"

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Bravo, vous avez gagné !");
            
            // Appeler les effets du joueur
            PlayerController player = other.GetComponent<PlayerController>();
            player.BlinkCube();
            player.PlayWinSound();

            // Afficher le texte à l'écran
            winText.gameObject.SetActive(true);
        }
    }
}
