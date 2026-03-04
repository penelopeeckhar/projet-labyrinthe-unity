using UnityEngine;

public class CoinCollector : MonoBehaviour
{
    // === VARIABLES PUBLIQUES ===
    public AudioClip coinSound;        // Son à jouer lors de la collecte
    public int pointsPerCoin = 10;     // Points gagnés par coin
    
    // === VARIABLES PRIVÉES ===
    private GameManager gameManager;   // Référence au GameManager
    private AudioSource audioSource;   // Composant Audio Source
    private Renderer playerRenderer;   // Pour changer la couleur du joueur (optionnel)

    // === START ===
    void Start()
    {
        // Trouve le GameManager dans la scène
        gameManager = FindObjectOfType<GameManager>();
        
        // Récupère l'AudioSource du Player
        audioSource = GetComponent<AudioSource>();
        
        // Récupère le Renderer (pour changer la couleur)
        playerRenderer = GetComponent<Renderer>();
        
        // Vérification de sécurité
        if (gameManager == null)
        {
            Debug.LogError(" GameManager introuvable ! Assurez-vous qu'il est dans la scène.");
        }
    }

    // === ONTRIGGERENTER : Détecte les collisions avec les Triggers ===
    void OnTriggerEnter(Collider other)
    {
        // Vérifie si c'est un Coin
        if (other.CompareTag("Coin"))
        {
            CollectCoin(other.gameObject);
        }
        
    }

    // === MÉTHODE : Collecter un Coin ===
    void CollectCoin(GameObject coin)
    {
        // Joue le son
        if (coinSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(coinSound);
        }
        
        // Ajoute des points via le GameManager
        if (gameManager != null)
        {
            gameManager.AddScore(pointsPerCoin);
        }
        
        // Change la couleur du joueur temporairement (feedback visuel)
        if (playerRenderer != null)
        {
            playerRenderer.material.color = Color.yellow;
            Invoke("ResetPlayerColor", 0.2f); // Retour à la couleur normale après 0.2s
        }
        
        // Détruit le coin
        Destroy(coin);
        
        // Message dans la console
        Debug.Log(" Coin collecté ! +" + pointsPerCoin + " points");
    }

    // === MÉTHODE : Réinitialiser la couleur du joueur ===
    void ResetPlayerColor()
    {
        if (playerRenderer != null)
        {
            playerRenderer.material.color = Color.cyan; // Ou votre couleur d'origine
        }
    }

    // === ONCOLLISIONENTER : Détecte les collisions normales ===
    void OnCollisionEnter(Collision collision)
    {
        // Collision avec un obstacle
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("Collision avec un obstacle !");
            if (playerRenderer != null)
            {
                playerRenderer.material.color = Color.red;
                Invoke("ResetPlayerColor", 0.5f);
            }
        }
    }
}