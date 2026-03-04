using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // === VARIABLES PUBLIQUES (modifiables dans l'Inspector) ===
    public float speed = 10f;  // Vitesse de déplacement du joueur
    
    // === VARIABLES PRIVÉES (utilisées uniquement dans le script) ===
    private Rigidbody rb;      // Référence au Rigidbody du joueur
    private Renderer rend;     // Référence au Renderer pour changer la couleur

    // === START : Appelé UNE SEULE FOIS au démarrage ===
    void Start()
    {
        // Récupère le composant Rigidbody attaché au joueur
        rb = GetComponent<Rigidbody>();
        
        // Récupère le composant Renderer attaché au joueur (pour les couleurs)
        rend = GetComponent<Renderer>();
    }

    // === UPDATE : Appelé À CHAQUE FRAME (60-120 fois par seconde) ===
    void Update()
    {
        // Récupère les inputs du clavier (WASD ou flèches)
        float moveX = Input.GetAxis("Horizontal");  // A/D ou flèches gauche/droite → valeur entre -1 et 1
        float moveZ = Input.GetAxis("Vertical");    // W/S ou flèches haut/bas → valeur entre -1 et 1
        
        // Crée un vecteur de mouvement 3D
        // Y = 0 car on ne veut pas que le joueur monte/descende
        Vector3 movement = new Vector3(moveX, 0, moveZ);
        
        // Applique une FORCE au Rigidbody pour déplacer le joueur
        // La force est proportionnelle à la vitesse (speed)
        rb.AddForce(movement * speed); 
    }

    // === ONCOLLISIONENTER : Appelé quand le joueur TOUCHE un objet SOLIDE ===
    void OnCollisionEnter(Collision collision)
    {
        // Vérifie si l'objet touché a le TAG "Obstacle"
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            // Change la couleur du JOUEUR en ROUGE
            rend.material.color = Color.red;
            
            // Affiche un message dans la Console de Unity
            Debug.Log("ATTENTION ! Collision avec un obstacle !");
        }
    }

    // === ONTRIGGERENTER : Appelé quand le joueur ENTRE dans un objet TRIGGER ===
    void OnTriggerEnter(Collider other)
    {
        // Vérifie si l'objet est une zone de victoire (TAG "TargetZone")
        if (other.CompareTag("TargetZone"))
        {
            // Change la couleur de la ZONE en JAUNE (pas le joueur !)
            other.GetComponent<Renderer>().material.color = Color.yellow;
            
            // Affiche un MESSAGE DE VICTOIRE dans la Console
            Debug.Log(" BRAVO ! Vous avez atteint une zone de victoire !");
        }
    }
}