using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody rb;
    public AudioSource winSound;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Déplacement du cube
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        Vector3 movement = new Vector3(moveX, 0, moveZ);
        rb.MovePosition(transform.position + movement * speed * Time.deltaTime);

        // 🟨 Changer la couleur avec la barre d’espace
        if (Input.GetKeyDown(KeyCode.Space))
        {
            GetComponent<Renderer>().material.color =
                new Color(Random.value, Random.value, Random.value);
        }
    }

    public void PlayWinSound()
    {
        if (winSound != null)
        {
            winSound.Play();
        }
        else
        {
            Debug.LogWarning("⚠️ Aucun AudioSource assigné dans PlayerController !");
        }
    }

    public void BlinkCube()
    {
        StartCoroutine(BlinkCoroutine());
    }

    private IEnumerator BlinkCoroutine()
    {
        Renderer rend = GetComponent<Renderer>();
        for (int i = 0; i < 5; i++)
        {
            rend.material.color = Color.yellow;
            yield return new WaitForSeconds(0.2f);
            rend.material.color = Color.white;
            yield return new WaitForSeconds(0.2f);
        }
    }
}
