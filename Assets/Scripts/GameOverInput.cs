using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverInput : MonoBehaviour
{
    private GameManager gm;

    void Start()
    {
        gm = GetComponent<GameManager>();
    }

    void Update()
    {
        // Solo funciona cuando hay Game Over
        if (gm == null || gm.lives > 0) return;

        // Boton A del controller derecho para reiniciar
        if (OVRInput.GetDown(OVRInput.Button.One))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}