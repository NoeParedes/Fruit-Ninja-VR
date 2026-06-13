using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombSlice : MonoBehaviour
{
    public float minSwingSpeed = 1.5f;
    public GameObject explosionEffectPrefab;  // opcional

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Sword"))
        {
            SwordController sword = other.GetComponent<SwordController>();
            if (sword != null && sword.currentSpeed >= minSwingSpeed)
            {
                ExplodeBomb();
            }
        }
    }

    private void ExplodeBomb()
    {
        // Efecto de explosion (opcional)
        if (explosionEffectPrefab != null)
            Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);

        // Quitar una vida al jugador
        GameManager.Instance.LoseLife();

        Debug.Log("BOMBA cortada! Vida perdida.");
        Destroy(gameObject);
    }
}