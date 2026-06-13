using UnityEngine;

public class FruitSlice : MonoBehaviour
{
    [Header("Configuración de UX")]
    [Tooltip("Velocidad mínima del swing (en m/s) para registrar un corte válido.")]
    public float minSwingSpeed = 1.5f; 

    [Header("Prefabs de Efectos y Mitades")]
    public GameObject sliceEffectPrefab;  // Sistema de partículas (jugo)
    public GameObject fruitHalfPrefab;    // El modelo de la mitad de la fruta

    private void OnTriggerEnter(Collider other)
    {
        // Verificamos si el objeto que atravesó la fruta tiene el Tag de la espada
        if (other.CompareTag("Sword"))
        {
            SwordController sword = other.GetComponent<SwordController>();
            
            // Validamos que el script exista y que la velocidad supere el umbral de prevención de errores
            if (sword != null && sword.currentSpeed >= minSwingSpeed)
            {
                // Extraemos el vector neta de velocidad (dirección + magnitud)
                Vector3 totalSwordVelocity = sword.GetVelocityVector();

                // Seguro de caída: Si el vector es extrañamente cero, forzamos una dirección hacia abajo
                if (totalSwordVelocity == Vector3.zero)
                {
                    totalSwordVelocity = Vector3.down;
                }

                // Ejecutamos el corte angular
                SliceFruit(totalSwordVelocity);
            }
        }
    }

    private void SliceFruit(Vector3 swordVelocity)
    {
        Vector3 pos = transform.position;

        // 1. Instanciar el efecto de jugo (partículas)
        if (sliceEffectPrefab != null)
        {
            Instantiate(sliceEffectPrefab, pos, Quaternion.identity);
        }

        if (fruitHalfPrefab != null)
        {
            // 2. Calcular la dirección del corte (perpendicular a la velocidad del tajo y al frente "Z")
            Vector3 cutNormal = Vector3.Cross(swordVelocity.normalized, Vector3.forward);
            
            // 3. Crear la rotación espacial alineada al vector del golpe de la espada
            Quaternion cutRotation = Quaternion.LookRotation(swordVelocity, cutNormal);

            // 4. Instanciar mitad izquierda rotada y empujarla hacia su izquierda local según el tajo
            GameObject left = Instantiate(fruitHalfPrefab, pos, cutRotation);
            Rigidbody rbL = left.GetComponent<Rigidbody>();
            if (rbL != null)
            {
                // Se desplaza hacia su izquierda relativa combinada con un leve impulso hacia arriba
                rbL.velocity = (-left.transform.right * 2.5f) + (Vector3.up * 3f);
                rbL.angularVelocity = Random.insideUnitSphere * 5f;
            }
            Destroy(left, 2.0f); // Limpieza automática en 2 segundos para liberar RAM

            // 5. Instanciar mitad derecha rotada y empujarla en la dirección opuesta
            GameObject right = Instantiate(fruitHalfPrefab, pos, cutRotation);
            Rigidbody rbR = right.GetComponent<Rigidbody>();
            if (rbR != null)
            {
                // Se desplaza hacia su derecha relativa combinada con el impulso vertical
                rbR.velocity = (right.transform.right * 2.5f) + (Vector3.up * 3f);
                rbR.angularVelocity = Random.insideUnitSphere * 5f;
            }
            Destroy(right, 2.0f); // Limpieza automática en 2 segundos
        }

        // 6. Añadir los puntos al HUD global a través del GameManager (Singleton)
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(10);
        }

        // 7. Destruir la fruta entera original de la escena
        Destroy(gameObject);
    }
}