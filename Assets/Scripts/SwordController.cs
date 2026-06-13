using UnityEngine;

public class SwordController : MonoBehaviour
{
    [HideInInspector] public float currentSpeed;
    [HideInInspector] public Vector3 swingDirection; 

    private Vector3 lastPosition;
    private Vector3 velocityVector; // <-- Guardamos el vector neto de velocidad aquí

    void Start()
    {
        lastPosition = transform.position;
    }

    void Update()
    {
        Vector3 displacement = transform.position - lastPosition;
        
        // Calculamos el vector de velocidad completo (metros por segundo)
        velocityVector = displacement / Time.deltaTime;
        
        // Calculamos la velocidad escalar
        currentSpeed = displacement.magnitude / Time.deltaTime;
        
        // Guardamos la dirección del movimiento en el espacio 3D
        if (displacement.magnitude > 0.001f)
        {
            swingDirection = displacement.normalized;
        }

        lastPosition = transform.position;
    }

    public Vector3 GetVelocityVector()
    {
        return velocityVector;
    }
}