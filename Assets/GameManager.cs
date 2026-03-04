using UnityEngine;
using TMPro; // IMPORTANT : Pour utiliser TextMeshPro

public class GameManager : MonoBehaviour
{
    // === VARIABLES PUBLIQUES (à remplir dans l'Inspector) ===
    public TextMeshProUGUI scoreText;  // Référence au texte du score
    public GameObject winPanel;        // Panneau de victoire (optionnel)
    public int totalCoins = 3;         // Nombre total de coins dans la scène
    
    // === VARIABLES PRIVÉES ===
    private int score = 0;             // Score actuel
    private int coinsCollected = 0;    // Nombre de coins ramassés

    // === START : Initialisation ===
    void Start()
    {
        // Affiche le score initial
        UpdateScoreText();
        
        // Cache le panneau de victoire si vous en avez un
        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }
    }

    // === MÉTHODE : Ajouter des Points ===
    public void AddScore(int points)
    {
        score += points;              // Augmente le score
        coinsCollected++;             // Incrémente le compteur de coins
        UpdateScoreText();            // Met à jour l'affichage
        
        // Vérifie si tous les coins sont collectés
        if (coinsCollected >= totalCoins)
        {
            Victory();
        }
    }

    // === MÉTHODE : Mettre à jour le texte du score ===
    void UpdateScoreText()
    {
        scoreText.text = "Score : " + score;
    }

    // === MÉTHODE : Victoire ===
    void Victory()
    {
        Debug.Log("VICTOIRE ! Tous les coins ont été collectés !");
        scoreText.text = "VICTOIRE ! Score Final : " + score;
        
        // Affiche le panneau de victoire si vous en avez créé un
        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }
        
    }

  
}